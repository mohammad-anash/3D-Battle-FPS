using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    [Header("Vision Settings")]
    [SerializeField, Range(20f, 100f)] private float _visionDistance = 20f;
    [SerializeField, Range(0f, 360f)] private float _visionAngle = 90f;

    [Header("References")]
    [SerializeField] private EnemyBlackboard _board;
    [SerializeField] private Transform _eyePosition;
    [SerializeField] private LayerMask _obstacleLayer;

    public bool CanSeePlayer { get; private set; }


     private void Awake()
    {
        if (_board == null)
        {
            Debug.LogWarning("EnemyVision: Please assign EnemyBlackboard!", this);
            enabled = false;
        }
    }

    private void Update()
    {
        if (_board == null || !_board.IsValid || _board.IsDead)
        {
            CanSeePlayer = false;

            if (_board != null)
                _board.CanSeePlayer = false;

            return; // <-- Moved outside so a null _board still exits safely!
        }

        CanSeePlayer = CheckPlayerVisibility();
        _board.CanSeePlayer = CanSeePlayer;
    }

    private bool CheckPlayerVisibility()
    {
        if (!_board.IsPlayerAlive || _eyePosition == null)
            return false;

        // EnemyBlackboard already handles falling back to _player if _playerChestPoint is null!
        Vector3 targetPosition = _board.PlayerChestPoint.position;

        Vector3 directionToPlayer = targetPosition - _eyePosition.position;

        // 1. Distance check
        if (directionToPlayer.sqrMagnitude > _visionDistance * _visionDistance)
            return false;

        // 2. Field of view check
        float angle = Vector3.Angle(
            _eyePosition.forward,
            directionToPlayer
        );

        if (angle > _visionAngle * 0.5f)
            return false;

        // 3. Obstacle check
        bool isBlocked = Physics.Raycast(
            _eyePosition.position,
            directionToPlayer.normalized,
            directionToPlayer.magnitude,
            _obstacleLayer,
            QueryTriggerInteraction.Ignore
        );

        return !isBlocked;
    }

    private void OnDrawGizmosSelected()
    {
        if (_eyePosition == null)
            return;

        Gizmos.color = CanSeePlayer ? Color.green : Color.red;

        Gizmos.DrawRay(
            _eyePosition.position,
            _eyePosition.forward * _visionDistance
        );
    }
}
