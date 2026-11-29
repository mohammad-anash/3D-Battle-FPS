using DG.Tweening;
using UnityEngine;

// One shared fade and zoom for every panel (note, keypad, ending).
// It only shows and hides. It knows nothing about notes or safes.
[RequireComponent(typeof(CanvasGroup))]
public class UIPanel : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField, Min(0f)] private float _animationDuration = 0.3f;
    [SerializeField, Range(0.5f, 1f)] private float _startScale = 0.9f;

    private CanvasGroup _canvasGroup;
    private RectTransform _rectTransform;
    private Vector3 _shownScale = Vector3.one;
    private bool _isCached;

    private Tween _animationTween;
    private bool _isVisible;

    public bool IsVisible => _isVisible;

    private void Awake()
    {
        CacheReferences();
    }

    // Safe to call multiple times.
    private void CacheReferences()
    {
        if (_isCached)
            return;

        _canvasGroup = GetComponent<CanvasGroup>();
        _rectTransform = GetComponent<RectTransform>();
        _shownScale = _rectTransform.localScale;

        _isCached = true;
    }

    public void Show()
    {
        CacheReferences();

        // Start from the hidden state so the animation is visible.
        if (!gameObject.activeSelf)
        {
            _canvasGroup.alpha = 0f;
            _rectTransform.localScale = _shownScale * _startScale;

            gameObject.SetActive(true);
        }

        _isVisible = true;
        SetClickable(true);

        StartAnimation(1f);
    }

    public void Hide()
    {
        CacheReferences();

        _isVisible = false;

        // A hiding panel must stop catching clicks immediately.
        SetClickable(false);

        if (!gameObject.activeSelf)
            return;

        StartAnimation(0f);
    }

    // Hides immediately without animation.
    public void HideImmediate()
    {
        CacheReferences();

        KillAnimation();

        _isVisible = false;

        SetClickable(false);

        _canvasGroup.alpha = 0f;
        _rectTransform.localScale = _shownScale * _startScale;

        gameObject.SetActive(false);
    }

    // Controls whether the panel can receive UI interactions.
    private void SetClickable(bool clickable)
    {
        _canvasGroup.interactable = clickable;
        _canvasGroup.blocksRaycasts = clickable;
    }

    private void StartAnimation(float targetAlpha)
    {
        KillAnimation();

        // If this object or its parent is inactive,
        // skip the animation and apply the final state.
        if (!isActiveAndEnabled)
        {
            Debug.LogWarning(
                "UIPanel: The panel or one of its parents is inactive. Skipping the animation.",
                this
            );

            ApplyFinalState(targetAlpha);
            return;
        }

        Vector3 targetScale = targetAlpha > 0f
            ? _shownScale
            : _shownScale * _startScale;

        _animationTween = DOTween.Sequence()
            .Join(_canvasGroup.DOFade(targetAlpha, _animationDuration))
            .Join(_rectTransform.DOScale(targetScale, _animationDuration))
            .SetEase(Ease.InOutSine)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                _animationTween = null;
                ApplyFinalState(targetAlpha);
            });
    }

    private void ApplyFinalState(float targetAlpha)
    {
        _canvasGroup.alpha = targetAlpha;

        _rectTransform.localScale = targetAlpha > 0f
            ? _shownScale
            : _shownScale * _startScale;

        SetClickable(targetAlpha > 0f);

        if (targetAlpha <= 0f)
            gameObject.SetActive(false);
    }

    private void KillAnimation()
    {
        if (_animationTween == null)
            return;

        _animationTween.Kill();
        _animationTween = null;
    }

    private void OnDisable()
    {
        KillAnimation();
    }

    private void OnDestroy()
    {
        KillAnimation();
    }
}
