using UnityEngine;

public class WeaponRecoil : MonoBehaviour
{
    [Header("Recoil Settings")]
    [SerializeField, Min(0f)] private float _kickDistance = 0.06f;
    [SerializeField, Min(0f)] private float _maxDistance = 0.15f;
    [SerializeField, Min(0.1f)] private float _recoverySpeed = 12f;

    private Vector3 _originalPosition;
    private float _currentOffset;

    private void Awake()
    {
        _originalPosition = transform.localPosition;
    }

    private void Update()
    {
        if (_currentOffset <= 0f)
            return;

        // Same recovery at any frame rate
        _currentOffset *= Mathf.Exp(-_recoverySpeed * Time.deltaTime);

        if (_currentOffset < 0.0005f)
            _currentOffset = 0f;

        ApplyOffset();
    }

    public void ApplyRecoil()
    {
        _currentOffset = Mathf.Min(_currentOffset + _kickDistance, _maxDistance);
        ApplyOffset();
    }

    private void ApplyOffset()
    {
        transform.localPosition = _originalPosition - Vector3.forward * _currentOffset;
    }

    private void OnDisable()
    {
        // A respawn can turn the player off in the middle of a kick
        _currentOffset = 0f;
        transform.localPosition = _originalPosition;
    }
}