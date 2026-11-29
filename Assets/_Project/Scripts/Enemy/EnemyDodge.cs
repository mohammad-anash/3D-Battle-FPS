using UnityEngine;
using UnityEngine.AI;

// Decides how the enemy moves sideways while it holds position and shoots.
// It does NOT move the enemy. EnemyHunt asks it for a velocity and applies it,
// so EnemyHunt stays the only script that moves the agent.
public class EnemyDodge : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyBlackboard _board;
    [Tooltip("Optional. Without it the enemy only strafes at random.")]
    [SerializeField] private PlayerShooting _playerShooting;

    [Header("Random Strafe")]
    [SerializeField, Min(0f)] private float _strafeSpeed = 3.5f;
    [SerializeField, Min(0.1f)] private float _minChangeTime = 1f;
    [SerializeField, Min(0.1f)] private float _maxChangeTime = 2.5f;
    [Tooltip("Chance to stand still for a moment instead of moving.")]
    [SerializeField, Range(0f, 1f)] private float _pauseChance = 0.15f;

    [Header("Dodge (when the player shoots at the enemy)")]
    [Tooltip("Chance to dodge once per cooldown, when the player aims at the enemy and shoots.")]
    [SerializeField, Range(0f, 1f)] private float _dodgeChance = 0.4f;
    [SerializeField, Min(0f)] private float _dodgeSpeed = 6f;
    [SerializeField, Min(0.05f)] private float _dodgeDuration = 0.25f;
    [Tooltip("Time before it reacts to a shot.")]
    [SerializeField, Min(0f)] private float _reactionTime = 0.15f;
    [SerializeField, Min(0f)] private float _dodgeCooldown = 1.2f;
    [Tooltip("The enemy counts as 'aimed at' if the player looks within this angle of it.")]
    [SerializeField, Range(1f, 30f)] private float _aimedAtAngle = 8f;
    [SerializeField, Min(1f)] private float _maxAimDistance = 35f;

    [Header("Movement")]
    [SerializeField, Min(1f)] private float _acceleration = 25f;
    [Tooltip("Stops the enemy before a wall or the edge of the NavMesh.")]
    [SerializeField, Min(0.1f)] private float _wallCheckDistance = 1.2f;
    [Tooltip("How strongly it moves toward or away from the player to keep its distance.")]
    [SerializeField, Range(0f, 1f)] private float _distanceCorrection = 0.35f;

    private Vector3 _velocity;
    private int _strafeSide;
    private float _nextChangeTime;

    private bool _dodgePending;
    private Vector3 _dodgeDirection;
    private float _dodgeStartTime;
    private float _dodgeEndTime;
    private float _nextDodgeTime;

    private bool HasInvalidSetup => _board == null || !_board.IsValid || _board.IsDead;

    private void Awake()
    {
        if (_board == null)
            Debug.LogError("EnemyDodge: Assign EnemyBlackboard.", this);
    }

    private void OnValidate()
    {
        if (_maxChangeTime < _minChangeTime)
            _maxChangeTime = _minChangeTime;
    }

    private void OnEnable()
    {
        if (_board != null)
            _board.OnRespawned += ResetDodge;

        if (_playerShooting != null)
            _playerShooting.ShotFired += OnPlayerShot;
    }

    private void OnDisable()
    {
        if (_board != null)
            _board.OnRespawned -= ResetDodge;

        if (_playerShooting != null)
            _playerShooting.ShotFired -= OnPlayerShot;
    }

    // Call this every frame while the enemy holds position. Returns units per second.
    public Vector3 GetStrafeVelocity(float preferredDistance)
    {
        if (HasInvalidSetup || !_board.Agent.isOnNavMesh)
            return Vector3.zero;

        Vector3 toPlayer = _board.Player.position - transform.position;
        toPlayer.y = 0f;

        float distance = toPlayer.magnitude;

        if (distance < 0.1f)
            return Vector3.zero;

        toPlayer /= distance;

        Vector3 targetVelocity = IsDodging()
            ? GetDodgeVelocity()
            : GetStrafeTargetVelocity(toPlayer, distance, preferredDistance);

        // Smooth, so it speeds up and slows down instead of snapping
        _velocity = Vector3.MoveTowards(
            _velocity,
            targetVelocity,
            _acceleration * Time.deltaTime
        );

        return _velocity;
    }

    // Call this when the enemy stops holding position, or respawns
    public void ResetDodge()
    {
        _velocity = Vector3.zero;
        _strafeSide = 0;
        _nextChangeTime = 0f;
        _dodgePending = false;
    }

    // ---------- Dodge ----------

    private void OnPlayerShot()
    {
        if (HasInvalidSetup || _dodgePending || Time.time < _nextDodgeTime)
            return;

        if (!TryGetAwayFromAim(out Vector3 awayFromAim))
            return;

        // One roll per cooldown, so a burst of shots is not a new roll for every bullet
        _nextDodgeTime = Time.time + _dodgeCooldown;

        if (Random.value > _dodgeChance)
            return;

        _dodgePending = true;
        _dodgeDirection = awayFromAim;
        _dodgeStartTime = Time.time + _reactionTime;
        _dodgeEndTime = _dodgeStartTime + _dodgeDuration;
    }

    private bool TryGetAwayFromAim(out Vector3 awayFromAim)
    {
        awayFromAim = Vector3.zero;

        Transform player = _board.Player;
        Vector3 toEnemy = transform.position - player.position;
        toEnemy.y = 0f;

        float distance = toEnemy.magnitude;

        if (distance < 0.5f || distance > _maxAimDistance)
            return false;

        Vector3 aim = player.forward;
        aim.y = 0f;

        if (aim.sqrMagnitude < 0.0001f)
            return false;

        aim.Normalize();

        // The player is not looking at the enemy, so there is nothing to dodge
        if (Vector3.Angle(aim, toEnemy) > _aimedAtAngle)
            return false;

        Vector3 aimRight = Vector3.Cross(Vector3.up, aim);
        float offset = Vector3.Dot(toEnemy, aimRight);

        // Step to the side the enemy is already on, so it leaves the aim line
        float sign = Mathf.Abs(offset) > 0.2f
            ? Mathf.Sign(offset)
            : (Random.value < 0.5f ? -1f : 1f);

        awayFromAim = aimRight * sign;
        return true;
    }

    private bool IsDodging()
    {
        if (!_dodgePending)
            return false;

        // Still reacting, so it keeps strafing normally
        if (Time.time < _dodgeStartTime)
            return false;

        if (Time.time > _dodgeEndTime)
        {
            _dodgePending = false;
            return false;
        }

        return true;
    }

    private Vector3 GetDodgeVelocity()
    {
        // A wall or an edge is in the way, so the dodge is cancelled
        if (IsBlocked(_dodgeDirection))
        {
            _dodgePending = false;
            return Vector3.zero;
        }

        return _dodgeDirection * _dodgeSpeed;
    }

    // ---------- Random strafe ----------

    private Vector3 GetStrafeTargetVelocity(Vector3 toPlayer, float distance, float preferredDistance)
    {
        UpdateStrafeSide();

        if (_strafeSide == 0)
            return Vector3.zero;

        Vector3 direction = GetStrafeDirection(toPlayer, distance, preferredDistance);

        if (IsBlocked(direction))
        {
            // A wall or an edge: go the other way
            _strafeSide = -_strafeSide;
            direction = GetStrafeDirection(toPlayer, distance, preferredDistance);

            if (IsBlocked(direction))
                return Vector3.zero;
        }

        return direction * _strafeSpeed;
    }

    private void UpdateStrafeSide()
    {
        if (Time.time < _nextChangeTime)
            return;

        _nextChangeTime = Time.time + Random.Range(_minChangeTime, _maxChangeTime);

        if (Random.value < _pauseChance)
        {
            _strafeSide = 0;
            return;
        }

        int newSide = Random.value < 0.5f ? -1 : 1;

        // Most of the time it turns around, so it zigzags and does not drift
        if (_strafeSide != 0 && Random.value < 0.6f)
            newSide = -_strafeSide;

        _strafeSide = newSide;
    }

    private Vector3 GetStrafeDirection(Vector3 toPlayer, float distance, float preferredDistance)
    {
        // Facing the player, this is the enemy's right
        Vector3 side = Vector3.Cross(Vector3.up, toPlayer) * _strafeSide;

        // Moving sideways makes the distance grow, so it leans toward or away
        float correction = Mathf.Clamp((distance - preferredDistance) / 5f, -1f, 1f);

        return (side + toPlayer * correction * _distanceCorrection).normalized;
    }

    private bool IsBlocked(Vector3 direction)
    {
        Vector3 checkPos = transform.position + direction * _wallCheckDistance;
        return NavMesh.Raycast(transform.position, checkPos, out _, NavMesh.AllAreas);
    }
}
