using UnityEngine;
using UnityEngine.InputSystem;

// Put this on an empty object ("GunSway") that is the parent of the gun.
// The recoil script stays on the gun itself, so the two never fight.
public class WeaponSway : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _player;
    [Tooltip("Optional. Used to stop the bob while you are in the air.")]
    [SerializeField] private CharacterController _controller;

    [Header("Walk Bob")]
    [SerializeField, Min(0f)] private float _bobHeight = 0.005f;
    [SerializeField, Min(0f)] private float _bobSide = 0.01f;

    [Tooltip("Higher means faster steps.")]
    [SerializeField, Min(0.1f)] private float _walkBobSpeed = 9f;
    [SerializeField, Min(0.1f)] private float _runBobSpeed = 13f;

    [Tooltip("The player speed that counts as full speed (units per second).")]
    [SerializeField, Min(0.1f)] private float _fullSpeed = 6f;

    [Header("Look Sway")]
    [SerializeField, Min(0f)] private float _swayAmount = 0.03f;
    [SerializeField, Min(0f)] private float _maxSway = 0.04f;

    [Header("Breathing")]
    [SerializeField, Min(0f)] private float _breathHeight = 0.003f;
    [SerializeField, Min(0.1f)] private float _breathSpeed = 1.2f;

    [Header("Smoothing")]
    [Tooltip("Higher means the gun follows faster.")]
    [SerializeField, Min(0.1f)] private float _followSpeed = 12f;

    // A fast mouse turn, in pixels per second. It gives the full sway amount.
    private const float FullLookSpeed = 600f;

    private Vector3 _restPosition;
    private Vector3 _lastPlayerPosition;
    private float _bobPhase;

    private bool HasInvalidSetup => _player == null;

    private void Awake()
    {
        if (HasInvalidSetup)
        {
            Debug.LogError("WeaponSway: Please assign the player.", this);
            return;
        }

        _restPosition = transform.localPosition;
        _lastPlayerPosition = _player.position;
    }

    private void OnEnable()
    {
        if (_player != null)
            _lastPlayerPosition = _player.position;
    }

    private void Update()
    {
        if (HasInvalidSetup || Time.deltaTime <= 0f)
            return;

        float moveFactor = GetMoveFactor();

        Vector3 target = _restPosition;
        target += GetBobOffset(moveFactor);
        target += GetLookSwayOffset();
        target += GetBreathOffset(moveFactor);

        // Same smoothness at any frame rate
        float blend = 1f - Mathf.Exp(-_followSpeed * Time.deltaTime);
        transform.localPosition = Vector3.Lerp(transform.localPosition, target, blend);
    }

    // 0 means standing still or in the air, 1 means full speed
    private float GetMoveFactor()
    {
        Vector3 delta = _player.position - _lastPlayerPosition;
        delta.y = 0f;

        _lastPlayerPosition = _player.position;

        bool isGrounded = _controller == null || _controller.isGrounded;

        if (!isGrounded)
            return 0f;

        float speed = delta.magnitude / Time.deltaTime;

        return Mathf.Clamp01(speed / _fullSpeed);
    }

    private Vector3 GetBobOffset(float moveFactor)
    {
        float bobSpeed = Mathf.Lerp(_walkBobSpeed, _runBobSpeed, moveFactor);

        // The walk cycle only moves forward while we are walking
        _bobPhase += bobSpeed * moveFactor * Time.deltaTime;

        float up = Mathf.Sin(_bobPhase) * _bobHeight;
        float side = Mathf.Cos(_bobPhase) * _bobSide;

        // The size grows with speed, so it starts and stops smoothly
        return new Vector3(side, up, 0f) * moveFactor;
    }

    private Vector3 GetLookSwayOffset()
    {
        bool canLook = Mouse.current != null &&
                       Cursor.lockState == CursorLockMode.Locked;

        if (!canLook)
            return Vector3.zero;

        Vector2 lookSpeed = Mouse.current.delta.ReadValue() / Time.deltaTime;
        Vector2 sway = -lookSpeed / FullLookSpeed * _swayAmount;

        sway = Vector2.ClampMagnitude(sway, _maxSway);

        return new Vector3(sway.x, sway.y, 0f);
    }

    private Vector3 GetBreathOffset(float moveFactor)
    {
        // Breathing only shows when we stand still
        float breath = Mathf.Sin(Time.time * _breathSpeed) * _breathHeight;

        return new Vector3(0f, breath * (1f - moveFactor), 0f);
    }
}