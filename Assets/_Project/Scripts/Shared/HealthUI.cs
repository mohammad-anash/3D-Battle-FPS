using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class HealthUI : MonoBehaviour
{
    [Header("Health UI Settings")]
    [SerializeField] private Health _health;
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Image _fillImage;


    [Header("Health Colors")]
    [SerializeField] private Color _healthyColor = new Color(0.125f, 0.878f, 0.314f);
    [SerializeField] private Color _warningColor = new Color(1f, 0.824f, 0.122f);
    [SerializeField] private Color _criticalColor = new Color(1f, 0.125f, 0.125f);


    [Header("Animation Settings")]
    [SerializeField, Min(0f)] private float _animationDuration = 0.4f;

    private Tween _healthTween;

    private bool HasInvalidSetup =>
        _health == null || _healthSlider == null || _fillImage == null;

    private void Awake()
    {
        if (HasInvalidSetup)
            Debug.LogError("HealthUI: Please assign required references!", this);
    }

    private void OnEnable()
    {
        if (_health != null)
            _health.OnHealthChanged += OnHealthChanged;
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.OnHealthChanged -= OnHealthChanged;

        _healthTween?.Kill();
        _healthTween = null;
    }

    private void Start()
    {
        if (HasInvalidSetup)
            return;

        // The first value is set at once, without the animation
        UpdateHealthUI(_health.CurrentHealth, _health.MaxHealth, true);
    }

    private void OnHealthChanged(int currentHealth, int maxHealth)
    {
        if (HasInvalidSetup)
            return;

        UpdateHealthUI(currentHealth, maxHealth, false);
    }

    private void UpdateHealthUI(int currentHealth, int maxHealth, bool instant)
    {
        _healthTween?.Kill();

        float normalizedHealth = maxHealth > 0
            ? (float)currentHealth / maxHealth
            : 0f;

        if (instant || _animationDuration <= 0f)
        {
            _healthSlider.value = normalizedHealth;
        }
        else
        {
            _healthTween = _healthSlider
                .DOValue(normalizedHealth, _animationDuration)
                .SetEase(Ease.OutSine);
        }

        Color healthColor = GetHealthColor(normalizedHealth);

        _fillImage.color = healthColor;

        if (_healthText != null)
        {
            _healthText.text = $"{currentHealth} / {maxHealth}";
            _healthText.color = healthColor;
        }
    }

    private Color GetHealthColor(float normalizedHealth)
    {
        if (normalizedHealth > 0.6f)
            return _healthyColor;

        if (normalizedHealth > 0.3f)
            return _warningColor;

        return _criticalColor;
    }
}