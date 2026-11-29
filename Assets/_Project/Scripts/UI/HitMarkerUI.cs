using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class HitMarkerUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerShooting _shooting;
    [SerializeField] private Image[] _ticks;

    [Header("Hit")]
    [SerializeField] private Color _hitColor = Color.white;
    [SerializeField, Min(1f)] private float _hitScale = 1.3f;
    [SerializeField, Min(0.01f)] private float _hitDuration = 0.15f;

    [Header("Kill")]
    [SerializeField] private Color _killColor = new Color(1f, 0.3f, 0.31f);
    [SerializeField, Min(1f)] private float _killScale = 1.6f;
    [SerializeField, Min(0.01f)] private float _killDuration = 0.3f;

    [Header("Sound (optional)")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _hitClip;
    [SerializeField] private AudioClip _killClip;

    private CanvasGroup _canvasGroup;
    private Sequence _sequence;

    private bool HasInvalidSetup =>
        _shooting == null || _ticks == null || _ticks.Length == 0;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.alpha = 0f;

        if (HasInvalidSetup)
            Debug.LogError("HitMarkerUI: Please assign the shooting script and the ticks.", this);
    }

    private void OnEnable()
    {
        if (_shooting != null)
            _shooting.HitConfirmed += OnHitConfirmed;
    }

    private void OnDisable()
    {
        if (_shooting != null)
            _shooting.HitConfirmed -= OnHitConfirmed;

        _sequence?.Kill();
        _sequence = null;

        if (_canvasGroup != null)
            _canvasGroup.alpha = 0f;
    }

    private void OnHitConfirmed(bool isKill)
    {
        if (HasInvalidSetup)
            return;


        // A new hit restarts the marker, so fast shots never stack
        _sequence?.Kill();

        Color color = isKill ? _killColor : _hitColor;
        float startScale = isKill ? _killScale : _hitScale;
        float duration = isKill ? _killDuration : _hitDuration;

        foreach (Image tick in _ticks)
        {
            if (tick != null)
                tick.color = color;
        }

        transform.localScale = Vector3.one * startScale;
        _canvasGroup.alpha = 1f;

        _sequence = DOTween.Sequence()
            .Append(transform.DOScale(1f, duration).SetEase(Ease.OutQuad))
            .Join(_canvasGroup.DOFade(0f, duration).SetEase(Ease.InQuad))
            .SetLink(gameObject);

        PlaySound(isKill ? _killClip : _hitClip);
    }

    private void PlaySound(AudioClip clip)
    {
        if (_audioSource != null && clip != null)
            _audioSource.PlayOneShot(clip);
    }
}