using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class AmmoPickupNotification : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Canvas _canvas;
    [SerializeField] private TextMeshProUGUI _textPrefab;

    [Header("Animation Settings")]
    [SerializeField, Min(0.01f)] private float _duration = 1f;
    [SerializeField, Min(0f)] private float _moveDistance = 60f;

    [Header("Position Settings")]
    [SerializeField] private float _startY = 80f;
    [SerializeField] private float _randomXRange = 120f;

    private void OnEnable()
    {
        AmmoPickup.OnAmmoCollected += Show;
    }

    private void OnDisable()
    {
        AmmoPickup.OnAmmoCollected -= Show;
    }

    private void Show(int ammoAmount)
    {
        TextMeshProUGUI notification = Instantiate(_textPrefab, _canvas.transform);

        notification.text = $"+{ammoAmount} AMMO";
        notification.alpha = 1f;

        RectTransform rectTransform =
            notification.GetComponent<RectTransform>();

        float randomX = UnityEngine.Random.Range(
            -_randomXRange,
            _randomXRange
        );

        rectTransform.anchoredPosition =
            new Vector2(randomX, _startY);

        Sequence animation = DOTween.Sequence();

        animation.Join(
            rectTransform.DOAnchorPosY(
                _startY + _moveDistance,
                _duration
            ).SetEase(Ease.OutCubic)
        );

        animation.Join(
            notification.DOFade(0f, _duration)
        );

        animation.OnComplete(() =>
        {
            Destroy(notification.gameObject);
        });
    }
}
