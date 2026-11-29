using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class ArrowIndicator : MonoBehaviour
{
    [Header("Arrow Settings")]
    [SerializeField] private Health _health;
    [SerializeField, Min(0f)] private float _duration = 3f;

    [Header("Transforms References")]
    [SerializeField] private Transform _player;

    private CanvasGroup _canvasGroup;
    private RectTransform _rect;

    private Coroutine _indicatorRoutine;

    private bool HasInvalidSetup => _health == null || _player == null;

    private void Awake()
    {
        if (HasInvalidSetup)
        {
            Debug.LogWarning(
                "ArrowIndicator: Please assign required references."
            );

            enabled = false;
            return;
        }

        _rect = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();

        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = false;
    }

    private void OnEnable()
    {
        if (HasInvalidSetup) return;

        _health.OnDirectionalDamage += UpdateDirection;
    }

    private void OnDisable()
    {
        if (_health != null)
            _health.OnDirectionalDamage -= UpdateDirection;

        if (_indicatorRoutine != null)
        {
            StopCoroutine(_indicatorRoutine);
            _indicatorRoutine = null;
        }
    }

    private void UpdateDirection(float damageAmount, Vector3 sourcePosition)
    {
        Vector3 direction = sourcePosition - _player.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Vector3 localDirection = _player.InverseTransformDirection(direction.normalized);

        float angle = Mathf.Atan2(
            localDirection.x,
            localDirection.z
        ) * Mathf.Rad2Deg;

        _rect.localRotation = Quaternion.Euler(0f, 0f, -angle);

        if (_indicatorRoutine != null)
            StopCoroutine(_indicatorRoutine);

        _indicatorRoutine = StartCoroutine(ShowIndicator());
    }

    private IEnumerator ShowIndicator()
    {
        _canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(_duration);

        _canvasGroup.alpha = 0f;

        _indicatorRoutine = null;
    }
}
