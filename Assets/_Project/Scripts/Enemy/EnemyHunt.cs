using UnityEngine;
using UnityEngine.AI;

public class EnemyHunt : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyBlackboard _board;
    [Tooltip("Optional. Without it the enemy stands still while it shoots.")]
    [SerializeField] private EnemyDodge _enemyDodge;

    [Header("Hunt Settings")]
    [SerializeField] private float _stopDistance = 12f;
    [SerializeField] private float _resumeDistance = 15f;
    [Tooltip("The distance it tries to keep while it strafes.")]
    [SerializeField, Min(1f)] private float _preferredDistance = 10f;
    [SerializeField, Min(0f)] private float _turnSpeed = 360f;

    [SerializeField, Min(0f)] private float _sprintSpeed = 7.5f;
    [SerializeField, Min(0f)] private float _normalSpeed = 5.5f;
    [SerializeField, Min(0f)] private float _sprintDistance = 25f;

    private float _speed;
    private bool _isHoldingPosition;
    private bool _wasHolding;

    private Vector3 _lastDestination = Vector3.positiveInfinity;
    private float _nextRepathTime;

    private void Awake()
    {
        if (_board == null)
        {
            Debug.LogWarning("EnemyHunt: Please Assign EnemyBlackboard!", this);
            enabled = false;
            return;
        }

        _speed = _sprintSpeed;
    }

    private void OnEnable()
    {
        if (_board != null)
            _board.OnRespawned += ResetHunt;
    }

    private void OnDisable()
    {
        if (_board != null)
            _board.OnRespawned -= ResetHunt;
    }

    private void OnValidate()
    {
        if (_resumeDistance <= _stopDistance)
            _resumeDistance = _stopDistance + 2f;

        if (_preferredDistance > _stopDistance)
            _preferredDistance = _stopDistance;
    }

    private void Update()
    {
        if (_board == null || !_board.IsValid || _board.IsDead)
            return;

        NavMeshAgent agent = _board.Agent;
        if (agent == null || !agent.isOnNavMesh)
            return;

        // 1. Priority: Ammo seeking overrides hunting!
        if (_board.HasAmmoTarget)
        {
            StopHolding();

            agent.isStopped = false;
            agent.speed = _sprintSpeed;
            MoveTo(_board.AmmoTargetPosition);
            return;
        }

        if (!_board.IsPlayerAlive)
        {
            StopHolding();
            agent.isStopped = true;
            return;
        }

        Vector3 playerPos = _board.Player.position;
        float distance = Vector3.Distance(transform.position, playerPos);

        // Hysteresis: use different distances for stopping and resuming.
        float limit = _isHoldingPosition
            ? _resumeDistance
            : _stopDistance;

        _isHoldingPosition =
            _board.CanSeePlayer &&
            _board.HasAmmo &&
            distance <= limit;

        // 2. Hold position & strafe while shooting
        if (_isHoldingPosition)
        {
            _wasHolding = true;

            agent.isStopped = true;
            agent.updateRotation = false;

            FacePlayer(playerPos);
            Strafe();

            return;
        }

        StopHolding();

        // 3. Chase the player
        agent.isStopped = false;
        _speed = (distance > _sprintDistance) ? _sprintSpeed : _normalSpeed;
        agent.speed = _speed;

        MoveTo(playerPos);
    }

    private void Strafe()
    {
        if (_enemyDodge == null)
            return;

        Vector3 velocity = _enemyDodge.GetStrafeVelocity(_preferredDistance);

        if (velocity.sqrMagnitude > 0.0001f)
            _board.Agent.Move(velocity * Time.deltaTime);
    }

    private void StopHolding()
    {
        _isHoldingPosition = false;

        if (!_wasHolding)
            return;

        _wasHolding = false;

        NavMeshAgent agent = _board.Agent;
        agent.updateRotation = true;
        _lastDestination = Vector3.positiveInfinity;
        _nextRepathTime = 0f;

        if (_enemyDodge != null)
            _enemyDodge.ResetDodge();
    }

    private void FacePlayer(Vector3 playerPos)
    {
        Vector3 direction = playerPos - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f)
            return;

        Quaternion look = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            look,
            _turnSpeed * Time.deltaTime
        );
    }

    private void MoveTo(Vector3 target)
    {
        if (Time.time < _nextRepathTime ||
            (target - _lastDestination).sqrMagnitude < 1f)
            return;

        _board.Agent.SetDestination(target);

        _lastDestination = target;
        _nextRepathTime = Time.time + 0.25f;
    }

    public void ResetHunt()
    {
        _speed = _sprintSpeed;
        _isHoldingPosition = false;
        _wasHolding = false;

        _lastDestination = Vector3.positiveInfinity;
        _nextRepathTime = 0f;

        if (_enemyDodge != null)
            _enemyDodge.ResetDodge();

        NavMeshAgent agent = _board != null ? _board.Agent : null;
        if (agent != null && agent.isOnNavMesh)
        {
            agent.ResetPath();
            agent.isStopped = false;
            agent.updateRotation = true;
            agent.speed = _speed;
        }
    }
}
