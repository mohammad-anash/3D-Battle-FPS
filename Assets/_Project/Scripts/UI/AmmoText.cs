using UnityEngine;
using TMPro;
using DG.Tweening;

public class AmmoText : MonoBehaviour
{
  [Header("Ammo Text Settings")]
  [SerializeField] private AmmoInventory _playerAmmo;

  [Header("Animation Settings")]
  [SerializeField] private float _scaleMultiplier = 1.3f;
  [SerializeField] private float _animationDuration = 0.2f;

  [Header("Low Ammo Settings")]
  [SerializeField, Min(0)] private int _lowAmmoThreshold = 10;
  [SerializeField] private Color _lowAmmoColor = Color.red;

  private TMP_Text _text;
  private Vector3 _originalScale;
  private Color _originalColor;

  private Sequence _scaleTween;

  private void Awake()
  {
    _text = GetComponent<TMP_Text>();

    if (_text == null || _playerAmmo == null)
    {
      Debug.LogError("AmmoText: Please assign required references!", this);
      enabled = false;
      return;
    }

    _originalScale = transform.localScale;
    _originalColor = _text.color;

    UpdateText(_playerAmmo.CurrentAmmo);
  }

  private void OnEnable()
  {
    if (_playerAmmo != null)
      _playerAmmo.OnAmmoChanged += UpdateText;
  }

  private void OnDisable()
  {
    if (_playerAmmo != null)
      _playerAmmo.OnAmmoChanged -= UpdateText;

    _scaleTween?.Kill();
    transform.localScale = _originalScale;
  }

  private void UpdateText(int currentAmmo)
  {
    _text.text = currentAmmo.ToString();

    // Low Ammo Color
    if (currentAmmo < _lowAmmoThreshold)
    {
      _text.color = _lowAmmoColor;
    }
    else
    {
      _text.color = _originalColor;
    }

    AnimateText();
  }

  private void AnimateText()
  {
    _scaleTween?.Kill();

    transform.localScale = _originalScale;

    _scaleTween = DOTween.Sequence();

    _scaleTween.Append(
        transform.DOScale(
            _originalScale * _scaleMultiplier,
            _animationDuration
        ).SetEase(Ease.OutBack)
    );

    _scaleTween.Append(
        transform.DOScale(
            _originalScale,
            _animationDuration
        ).SetEase(Ease.OutSine)
    );
  }
}