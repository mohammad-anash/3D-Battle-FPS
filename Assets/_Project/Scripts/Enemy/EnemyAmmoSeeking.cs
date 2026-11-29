using UnityEngine;

public class EnemyAmmoSeeking : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyBlackboard _board;

    [Header("Seeking Settings")]
    [SerializeField, Min(0f)] private float _radius = 60f;
    [SerializeField] private LayerMask _ammoLayer;
    [SerializeField, Min(0)] private int _startSearchAmmo = 15;
    [SerializeField, Min(0)] private int _endSearchAmmo = 50;

    private AmmoPickup _targetAmmo;

    // Big enough for every box in the arena, or the nearest one can be missed
    private readonly Collider[] _results = new Collider[32];

    private bool _isSeeking;

    public bool AmmoSeeking => _isSeeking;
    public bool HasAmmoTarget => _board != null && _board.HasAmmoTarget;

    private void Awake()
    {
        if (_board == null)
        {
            Debug.LogWarning("EnemyAmmoSeeking: Please assign EnemyBlackboard!", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (_board != null)
            _board.OnRespawned += ResetSeeking;
    }

    private void OnDisable()
    {
        if (_board != null)
            _board.OnRespawned -= ResetSeeking;
    }

    private void OnValidate()
    {
        if (_endSearchAmmo <= _startSearchAmmo)
            _endSearchAmmo = _startSearchAmmo + 1;
    }

    private void Update()
    {
        if (_board == null || !_board.IsValid || _board.IsDead)
        {
            ClearAmmoTarget();
            return;
        }

        if (_board.CurrentAmmo <= _startSearchAmmo)
        {
            _isSeeking = true;
        }
        else if (_board.CurrentAmmo > _endSearchAmmo)
        {
            ResetSeeking();
            return;
        }

        if (!_isSeeking)
        {
            ClearAmmoTarget();
            return;
        }

        int count = Physics.OverlapSphereNonAlloc(
            transform.position,
            _radius,
            _results,
            _ammoLayer,
            QueryTriggerInteraction.Collide
        );

        _targetAmmo = null;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < count; i++)
        {
            AmmoPickup ammo = _results[i].GetComponentInParent<AmmoPickup>();

            if (ammo == null || !ammo.gameObject.activeInHierarchy)
                continue;

            float distance = (ammo.transform.position - transform.position).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                _targetAmmo = ammo;
            }
        }

        // Write the result onto the Blackboard for EnemyHunt to act on
        if (_targetAmmo != null)
        {
            _board.HasAmmoTarget = true;
            _board.AmmoTargetPosition = _targetAmmo.transform.position;
        }
        else
        {
            ClearAmmoTarget();
        }
    }

    public void ResetSeeking()
    {
        _targetAmmo = null;
        _isSeeking = false;
        ClearAmmoTarget();
    }

    public bool TryCollectAmmo(int amount)
    {
        if (_board == null || _board.AmmoInventory == null)
            return false;

        return _board.AmmoInventory.AddAmmo(amount) > 0;
    }

    private void ClearAmmoTarget()
    {
        if (_board == null)
            return;

        _board.HasAmmoTarget = false;
        _board.AmmoTargetPosition = Vector3.zero;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
