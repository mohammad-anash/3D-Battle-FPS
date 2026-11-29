using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class CrosshairUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerShooting _shooting;
    [SerializeField] private AmmoInventory _ammo;
    [SerializeField] private Health _playerHealth;
    [SerializeField] private Transform _player;
    [SerializeField] private Camera _aimCamera;

    [Header("Parts")]
    [SerializeField] private RectTransform _topTick;
    [SerializeField] private RectTransform _bottomTick;
    [SerializeField] private RectTransform _leftTick;
    [SerializeField] private RectTransform _rightTick;
    [SerializeField] private Image[] _images;

    [Header("Spread")]
    [SerializeField, Min(0f)] private float _baseGap = 8f;
    [SerializeField, Min(0f)] private float _moveGap = 6f;
    [SerializeField, Min(0.1f)] private float _runSpeed = 5f;
    [SerializeField, Min(0f)] private float _kickGap = 10f;
    [SerializeField, Min(0f)] private float _maxKick = 18f;
    [Tooltip("Pixels per second.")]
    [SerializeField, Min(1f)] private float _kickRecovery = 80f;
    [SerializeField, Min(0.01f)] private float _gapSmoothTime = 0.05f;

    [Header("Aim Check")]
    [Tooltip("Everything the ray can hit. Do not include the Player layer.")]
    [SerializeField] private LayerMask _aimMask = ~0;
    [SerializeField, Min(1f)] private float _aimDistance = 60f;
    [SerializeField] private LayerMask _targetPositionMask = ~0;

    [Header("Colors")]
    [SerializeField] private Color _normalColor = new Color(1f, 1f, 1f, 0.9f);
    [SerializeField] private Color _enemyColor = new Color(1f, 0.3f, 0.31f, 1f);
    [SerializeField] private Color _noAmmoColor = new Color(0.6f, 0.6f, 0.6f, 0.7f);
    [SerializeField, Min(1f)] private float _colorSpeed = 15f;

    private CanvasGroup _canvasGroup;
    private Color _currentColor;
    private Vector3 _lastPlayerPosition;

    private float _gap;
    private float _gapVelocity;
    private float _kick;


    public Vector3 AimTargetPosition { get; private set; }

    private bool HasInvalidSetup =>
        _shooting == null ||
        _ammo == null ||
        _playerHealth == null ||
        _player == null ||
        _aimCamera == null ||
        _topTick == null ||
        _bottomTick == null ||
        _leftTick == null ||
        _rightTick == null;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();

        if (HasInvalidSetup)
        {
            Debug.LogError("CrosshairUI: Please assign all references.", this);
            return;
        }

        _currentColor = _normalColor;
        _gap = _baseGap;
        _lastPlayerPosition = _player.position;
    }

    private void OnEnable()
    {
        if (_shooting != null)
            _shooting.ShotFired += OnShotFired;
    }

    private void OnDisable()
    {
        if (_shooting != null)
            _shooting.ShotFired -= OnShotFired;
    }

    private void Update()
    {
        if (HasInvalidSetup)
            return;

        float speed = GetPlayerSpeed();

        bool isVisible = Time.timeScale > 0f && _playerHealth.CurrentHealth > 0;
        _canvasGroup.alpha = isVisible ? 1f : 0f;

        if (!isVisible)
            return;

        UpdateAimTargetPosition();

        UpdateGap(speed);
        UpdateColor();
    }

    private void OnShotFired()
    {
        _kick = Mathf.Min(_kick + _kickGap, _maxKick);
    }

    private float GetPlayerSpeed()
    {
        Vector3 delta = _player.position - _lastPlayerPosition;
        delta.y = 0f;

        _lastPlayerPosition = _player.position;

        return Time.deltaTime > 0f ? delta.magnitude / Time.deltaTime : 0f;
    }

    private void UpdateGap(float speed)
    {
        _kick = Mathf.MoveTowards(_kick, 0f, _kickRecovery * Time.deltaTime);

        float moveFactor = Mathf.Clamp01(speed / _runSpeed);
        float targetGap = _baseGap + moveFactor * _moveGap + _kick;

        _gap = Mathf.SmoothDamp(_gap, targetGap, ref _gapVelocity, _gapSmoothTime);

        SetTick(_topTick, Vector2.up);
        SetTick(_bottomTick, Vector2.down);
        SetTick(_leftTick, Vector2.left);
        SetTick(_rightTick, Vector2.right);
    }

    private void SetTick(RectTransform tick, Vector2 direction)
    {
        float length = direction.y != 0f ? tick.rect.height : tick.rect.width;
        tick.anchoredPosition = direction * (_gap + length * 0.5f);
    }

    private void UpdateColor()
    {
        float blend = 1f - Mathf.Exp(-_colorSpeed * Time.deltaTime);
        _currentColor = Color.Lerp(_currentColor, GetTargetColor(), blend);

        foreach (Image image in _images)
        {
            if (image != null)
                image.color = _currentColor;
        }
    }

    private Color GetTargetColor()
    {
        if (!_ammo.HasAmmo)
            return _noAmmoColor;

        return IsAimingAtEnemy() ? _enemyColor : _normalColor;
    }

    private void UpdateAimTargetPosition()
    {
        Transform cameraTransform = _aimCamera.transform;

        if (Physics.Raycast(
            cameraTransform.position,
            cameraTransform.forward,
            out RaycastHit hit,
            _aimDistance,
            _targetPositionMask,
            QueryTriggerInteraction.Ignore))
        {
            AimTargetPosition = hit.point;
        }
        else
        {
            AimTargetPosition =
                cameraTransform.position +
                cameraTransform.forward * _aimDistance;
        }
    }


    private RaycastHit HitInformation(RaycastHit hit)
    {
        AimTargetPosition = hit.point;
        return hit;
    }

    private bool IsAimingAtEnemy()
    {
        Transform cameraTransform = _aimCamera.transform;

        // The first thing the ray hits decides, so a wall in front hides the enemy
        if (!Physics.Raycast(
                cameraTransform.position,
                cameraTransform.forward,
                out RaycastHit hit,
                _aimDistance,
                _aimMask,
                QueryTriggerInteraction.Ignore))
        {
            return false;
        }
        HitInformation(hit);

        Health target = hit.collider.GetComponentInParent<Health>();

        return target != null &&
               target != _playerHealth &&
               target.CurrentHealth > 0;
    }
}