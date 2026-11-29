using DG.Tweening;
using UnityEngine;
using System;

public class PlayerDamageFeedback : MonoBehaviour
{
    [Header("Damage Feedback Settings")]
    [SerializeField, Min(0f)] private float _fadeDuration = 0.4f;
    [SerializeField, Range(0f, 1f)] private float _targetAlpha = 0.5f;


    [Header("References")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private Health _health;

    private Tween _damageTween;

    private void Awake()
    {
        if (!HasValidSetup())
        {
            Debug.LogWarning("Please Assign The Required References");
        }
    }

    private void OnEnable()
    {
        if (_health != null)
            _health.OnDamaged += HandleDamage;
    }

    private void OnDisable()
    {
        _damageTween?.Kill();
        _damageTween = null;

        if (_health != null)
            _health.OnDamaged -= HandleDamage;
    }



    private void HandleDamage(int damage)
    {
        ShowDamageEffect();
    }


    private void ShowDamageEffect()
    {
        _damageTween?.Kill();

        _canvasGroup.alpha = _targetAlpha;

        _damageTween = _canvasGroup.DOFade(0f, _fadeDuration).SetEase(Ease.OutSine);
    }

    private bool HasValidSetup()
    {
        return _canvasGroup != null && _health != null;
    }
}