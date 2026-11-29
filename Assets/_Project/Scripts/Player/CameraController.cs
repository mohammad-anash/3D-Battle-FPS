using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _playerBody;
    [SerializeField] private SettingPanel _settingPanel;

    [Header("Look Settings")]
    [SerializeField, Min(0f)] private float _mouseSensitivity = 0.15f;
    [SerializeField, Min(0f)] private float _smoothTime = 0.05f;
    [SerializeField, Range(10f, 89f)] private float _maxLookAngle = 80f;

    private float _xRotation;
    private float _currentMouseX;
    private float _currentMouseY;
    private float _mouseXVelocity;
    private float _mouseYVelocity;
    private bool _wasLooking;
    private bool HasInvalidSetup => _playerBody == null || _settingPanel == null;

    private void Awake()
    {
        if (HasInvalidSetup)
            Debug.LogError("CameraController: Please Assign Required References.", this);
    }

    private void OnEnable()
    {
        if (_settingPanel == null) return;

        _settingPanel.OnMouseSensitivityValueChanged += UpdateMouseSensitivity;
    }

    private void OnDisable()
    {
        if (_settingPanel == null) return;

        _settingPanel.OnMouseSensitivityValueChanged -= UpdateMouseSensitivity;
    }

    private void UpdateMouseSensitivity(float value)
    {
        _mouseSensitivity = value * 0.02f;
    }

    private void Update()
    {
        if (HasInvalidSetup || Mouse.current == null)
            return;

        HandleCursorState();

        // A free cursor means a menu is open, and time 0 means the game is paused
        bool canLook = Cursor.lockState == CursorLockMode.Locked && Time.timeScale > 0f;

        if (!canLook)
        {
            _wasLooking = false;
            return;
        }

        // The first frame after a menu closes can hold a big mouse jump, so skip it
        if (!_wasLooking)
        {
            _wasLooking = true;
            ResetSmoothing();
            return;
        }

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float targetX = mouseDelta.x * _mouseSensitivity;
        float targetY = mouseDelta.y * _mouseSensitivity;

        _currentMouseX = Mathf.SmoothDamp(
            _currentMouseX, targetX, ref _mouseXVelocity, _smoothTime);

        _currentMouseY = Mathf.SmoothDamp(
            _currentMouseY, targetY, ref _mouseYVelocity, _smoothTime);

        _xRotation -= _currentMouseY;
        _xRotation = Mathf.Clamp(_xRotation, -_maxLookAngle, _maxLookAngle);

        transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        _playerBody.Rotate(Vector3.up * _currentMouseX);
    }

    private void HandleCursorState()
    {
        // Tab only works during play, not while a menu has paused the game
        if (Keyboard.current == null || Time.timeScale <= 0f)
            return;

        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            if (Cursor.lockState == CursorLockMode.Locked)
                CursorState.ShowCursor();
            else
                CursorState.HideCursor();
        }
    }

    private void ResetSmoothing()
    {
        _currentMouseX = 0f;
        _currentMouseY = 0f;
        _mouseXVelocity = 0f;
        _mouseYVelocity = 0f;
    }
}
