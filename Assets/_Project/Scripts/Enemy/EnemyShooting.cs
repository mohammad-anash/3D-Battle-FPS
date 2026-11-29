using UnityEngine;

public class EnemyShooting : MonoBehaviour, IBulletOwner
{
    [Header("References")]
    [SerializeField] private EnemyBlackboard _board;
    [SerializeField] private Transform _muzzlePoint;
    [SerializeField] private BulletPool _bulletPool;
    [SerializeField] private WeaponRecoil _weaponRecoil;

    [Header("Detection Settings")]
    [SerializeField, Min(0f)] private float _shootingRange = 40f;

    [Header("Shooting Settings")]
    [SerializeField, Min(0f)] private float _reactionDelay = 0.3f;
    [SerializeField, Min(0.01f)] private float _fireInterval = 0.1f;
    [Tooltip("If it loses sight for less than this time, it keeps its reaction.")]
    [SerializeField, Min(0f)] private float _lostSightGrace = 0.3f;
    [SerializeField] private SoundData _enemyGunShooting;

    private float _reactionTimer;
    private float _nextShotTime;
    private float _lastSeenTime;
    private bool _hasDetectedPlayer;

    public int CurrentAmmo => _board != null ? _board.CurrentAmmo : 0;

    private void Awake()
    {
        if (_board == null ||
            _muzzlePoint == null ||
            _bulletPool == null ||
            _enemyGunShooting == null ||
            _weaponRecoil == null)
        {
            Debug.LogError(
                "EnemyShooting: Assign all references!",
                this
            );

            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (_board != null)
            _board.OnRespawned += ResetShooting;
    }

    private void OnDisable()
    {
        if (_board != null)
            _board.OnRespawned -= ResetShooting;
    }

    // LateUpdate runs after the agent and the dodge have moved the enemy,
    // so the muzzle is exactly where the gun is drawn.
    private void LateUpdate()
    {
        if (_board == null || !_board.IsValid || _board.IsDead)
            return;

        if (!CanShootPlayer())
        {
            // A flicker of the line of sight must not restart the reaction time
            if (Time.time - _lastSeenTime > _lostSightGrace)
                _hasDetectedPlayer = false;

            return;
        }

        _lastSeenTime = Time.time;

        if (!_hasDetectedPlayer)
        {
            _hasDetectedPlayer = true;
            _reactionTimer = Time.time + _reactionDelay;
            return;
        }

        if (!_board.HasAmmo)
            return;

        if (Time.time < _reactionTimer)
            return;

        if (Time.time >= _nextShotTime)
            Shoot();
    }

    private bool CanShootPlayer()
    {
        if (!_board.IsPlayerAlive || !_board.CanSeePlayer)
            return false;

        float distance = Vector3.Distance(
            transform.position,
            _board.PlayerChestPoint.position
        );

        return distance <= _shootingRange;
    }

    private void Shoot()
    {
        Vector3 targetPosition = _board.PlayerChestPoint.position;

        Vector3 direction = (
            targetPosition - _muzzlePoint.position
        ).normalized;

        Quaternion bulletRotation = Quaternion.LookRotation(direction);

        Bullet bullet = _bulletPool.FireBullet(
            _muzzlePoint.position,
            bulletRotation
        );

        if (bullet == null)
            return;

        bullet.SetOwner(this);

        _weaponRecoil.ApplyRecoil();

        AudioManager.PlayAt(_enemyGunShooting, _muzzlePoint.position);
        _board.AmmoInventory.TryUseAmmo(1);

        _nextShotTime = Time.time + _fireInterval;
    }

    public void OnBulletHit(bool isKill)
    {
        // Enemy-specific hit response
    }

    public void ResetShooting()
    {
        _reactionTimer = 0f;
        _nextShotTime = 0f;
        _lastSeenTime = 0f;
        _hasDetectedPlayer = false;
    }
}
