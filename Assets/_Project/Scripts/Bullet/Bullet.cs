using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField, Range(10f, 150f)] private float _speed = 50f;
    [SerializeField, Min(0f)] private float _lifeTime = 1.5f;
    [SerializeField, Min(0)] private int _damage = 5;

    [Header("Visuals")]
    [SerializeField] private TrailRenderer _trail;

    private Rigidbody _rb;
    private IBulletOwner _owner;
    private GenericPool<Bullet> _pool; // <-- 1. Pool reference

    private float _timer;
    private bool _hasHit;
    private int _hitMask;
    private Vector3 _previousPosition;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();

        if (_trail == null)
            _trail = GetComponentInChildren<TrailRenderer>();

        _hitMask = BuildHitMask();
    }

    private void OnEnable()
    {
        _timer = 0f;
        _hasHit = false;
        _previousPosition = transform.position;

        // The bullet was moved while it was off, so remove the old trail
        if (_trail != null)
            _trail.Clear();
    }

    private void OnDisable()
    {
        _owner = null;

        if (_rb != null)
            _rb.linearVelocity = Vector3.zero;
    }

    public void SetOwner(IBulletOwner owner)
    {
        _owner = owner;
    }

    // <-- 2. Called by BulletPool when firing
    public void SetPool(GenericPool<Bullet> pool)
    {
        _pool = pool;
    }

    private void FixedUpdate()
    {
        if (_hasHit)
            return;

        // Look ahead for this step, so a thin edge can't be skipped
        float stepDistance = _speed * Time.fixedDeltaTime + 0.05f;

        if (Physics.Raycast(
                _rb.position,
                transform.forward,
                out RaycastHit hit,
                stepDistance,
                _hitMask,
                QueryTriggerInteraction.Ignore))
        {
            Hit(hit.collider, hit.point, hit.normal);
            return;
        }

        _previousPosition = _rb.position;
        _rb.linearVelocity = transform.forward * _speed;
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        if (_timer >= _lifeTime)
            ReturnToPool(); // <-- 3. Replaces SetActive(false)
    }

    private void OnTriggerEnter(Collider other)
    {
        // Pickups and other triggers should not stop a bullet
        if (other.isTrigger)
            return;

        GetImpactPoint(other, out Vector3 point, out Vector3 normal);
        Hit(other, point, normal);
    }

    private void Hit(Collider other, Vector3 point, Vector3 normal)
    {
        if (_hasHit)
            return;

        _hasHit = true;

        ImpactSurface surface = other.GetComponentInParent<ImpactSurface>();

        if (surface != null)
            surface.PlayImpact(point, normal);

        DealDamage(other);

        ReturnToPool(); // <-- 3. Replaces SetActive(false)
    }

    // <-- Clean single exit point for both timeout and collision
    private void ReturnToPool()
    {
        if (_pool != null)
            _pool.ReturnToPool(this);
        else
            gameObject.SetActive(false);
    }

    private void DealDamage(Collider other)
    {
        Health health = other.GetComponentInParent<Health>();

        if (health == null || health.CurrentHealth <= 0)
            return;

        int healthBefore = health.CurrentHealth;

        health.TakeDamage(_damage, transform.position);

        // The target can be invulnerable, so check that damage really happened
        if (health.CurrentHealth >= healthBefore)
            return;

        _owner?.OnBulletHit(health.CurrentHealth <= 0);
    }

    private void GetImpactPoint(Collider other, out Vector3 position, out Vector3 normal)
    {
        position = other.ClosestPoint(transform.position);
        normal = -transform.forward;

        Vector3 travel = transform.position - _previousPosition;
        float distance = travel.magnitude;

        if (distance <= 0.001f)
            return;

        Ray ray = new Ray(_previousPosition, travel.normalized);

        if (other.Raycast(ray, out RaycastHit hit, distance + 0.1f))
        {
            position = hit.point;
            normal = hit.normal;
        }
    }

    // Uses the Layer Collision Matrix, so the look-ahead hits the same
    // layers as the trigger does
    private int BuildHitMask()
    {
        int mask = 0;

        for (int layer = 0; layer < 32; layer++)
        {
            if (!Physics.GetIgnoreLayerCollision(gameObject.layer, layer))
                mask |= 1 << layer;
        }

        return mask;
    }
}
