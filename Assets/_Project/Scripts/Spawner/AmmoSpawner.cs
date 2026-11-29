using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AmmoSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [Tooltip("Time between spawn attempts")]
    [SerializeField, Min(1f)] private float _spawnInterval = 3f;

    [Tooltip("Maximum active pickups")]
    [SerializeField, Min(0)] private int _activePickups = 8;

    [Tooltip("Maximum attempts per spawn cycle")]
    [SerializeField, Min(1)] private int _attemptPerPickup = 50;

    [Tooltip("Minimum distance from spawn points")]
    [SerializeField, Min(0f)] private float _distanceSpawnPoints = 5f;

    [Tooltip("Minimum distance between pickups")]
    [SerializeField, Min(0f)] private float _distancePickupPoints = 2f;

    [Tooltip("Maximum allowed surface angle")]
    [SerializeField, Range(0f, 45f)] private float _maxSlope = 5f;

    [Tooltip("Height above the arena where the ray starts")]
    [SerializeField, Min(1f)] private float _rayHeight = 20f;

    [Tooltip("Maximum downward raycast distance")]
    [SerializeField, Min(1f)] private float _raycastDistance = 30f;

    [Tooltip("Radius used to check for obstacles")]
    [SerializeField, Min(0.1f)] private float _obstacleCheckRadius = 0.4f;

    [Header("Ramp Detection")]
    [Tooltip("Maximum distance to check above a potential spawn position")]
    [SerializeField, Min(0.1f)] private float _rampCheckHeight = 10f;

    private bool _rampDebugLogged;


    [Header("References & Layers")]
    [SerializeField] private GameObject _ammoPrefab;
    [SerializeField] private Transform _ammoParent;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private LayerMask _obstacleLayer;
    [SerializeField] private LayerMask _pickupLayer;


    [Header("Player And Enemy Spawn Positions")]
    [SerializeField] private Transform _playerSpawn;
    [SerializeField] private Transform _enemySpawn;


    [Header("Spawn Area Settings")]
    [SerializeField] private Vector3 _center = Vector3.zero;
    [SerializeField] private Vector2 _spawnAreaSize = new Vector2(50f, 50f);

    private readonly List<GameObject> _ammos = new List<GameObject>();


    private void Start()
    {
        if (_ammoPrefab == null ||
            _playerSpawn == null ||
            _ammoParent == null ||
            _enemySpawn == null)
        {
            Debug.LogError(
                "AmmoSpawner: Assign the ammo prefab and both spawn points.",
                this
            );

            enabled = false;
            return;
        }

        StartCoroutine(Spawner());
    }


    private IEnumerator Spawner()
    {
        while (true)
        {
            // Remove pickups that have been destroyed.
            _ammos.RemoveAll(ammo => ammo == null);

            // Spawn only when there is room.
            if (_ammos.Count < _activePickups)
            {
                _rampDebugLogged = false;

                for (int attempt = 0; attempt < _attemptPerPickup; attempt++)
                {
                    float randomX = Random.Range(
                        _center.x - _spawnAreaSize.x / 2f,
                        _center.x + _spawnAreaSize.x / 2f
                    );

                    float randomZ = Random.Range(
                        _center.z - _spawnAreaSize.y / 2f,
                        _center.z + _spawnAreaSize.y / 2f
                    );

                    Vector3 rayOrigin = new Vector3(randomX, _rayHeight, randomZ);

                    int surfaceMask = _groundLayer.value | _obstacleLayer.value;

                    if (!Physics.Raycast(
                        rayOrigin,
                        Vector3.down,
                        out RaycastHit hit,
                        _raycastDistance,
                        surfaceMask,
                        QueryTriggerInteraction.Ignore))
                    {
                        continue;
                    }

                    Vector3 candidatePosition = hit.point;

                    // Reject positions on or underneath ramps.
                    if (IsRampPosition(hit))
                        continue;

                    // Reject steep surfaces.
                    float surfaceAngle = Vector3.Angle(hit.normal, Vector3.up);

                    if (surfaceAngle > _maxSlope)
                        continue;

                    // Reject positions overlapping obstacles.
                    bool isObstacleOverlapping = Physics.CheckSphere(
                        candidatePosition,
                        _obstacleCheckRadius,
                        _obstacleLayer,
                        QueryTriggerInteraction.Ignore
                    );

                    if (isObstacleOverlapping)
                        continue;

                    // Reject positions too close to either spawn.
                    if (Vector3.Distance(candidatePosition, _playerSpawn.position) < _distanceSpawnPoints ||
                        Vector3.Distance(candidatePosition, _enemySpawn.position) < _distanceSpawnPoints)
                    {
                        continue;
                    }

                    // Reject positions too close to existing pickups.
                    bool isFarEnough = true;

                    foreach (GameObject ammo in _ammos)
                    {
                        if (Vector3.Distance(candidatePosition, ammo.transform.position) < _distancePickupPoints)
                        {
                            isFarEnough = false;
                            break;
                        }
                    }

                    if (!isFarEnough)
                        continue;

                    // Check for pickup colliders not represented
                    // in our tracking list.
                    if (Physics.CheckSphere(
                        candidatePosition,
                        _obstacleCheckRadius,
                        _pickupLayer,
                        QueryTriggerInteraction.Collide))
                    {
                        continue;
                    }

                    // Raise the pickup so its bottom rests on the surface.
                    float verticalOffset = _ammoPrefab.transform.localScale.y / 2f;

                    Vector3 spawnPosition = candidatePosition + Vector3.up * verticalOffset;

                    GameObject spawnedAmmo = Instantiate(
                        _ammoPrefab,
                        spawnPosition,
                        Quaternion.identity,
                        _ammoParent
                    );

                    _ammos.Add(spawnedAmmo);

                    // One pickup maximum per spawn cycle.
                    break;
                }
            }

            yield return new WaitForSeconds(_spawnInterval);
        }
    }


    private bool IsRampPosition(RaycastHit groundHit)
    {
        // First check whether the ray landed directly on a ramp.
        if (groundHit.collider.CompareTag("Ramp"))
        {
            LogRampRejection(groundHit.collider);
            return true;
        }

        // Start slightly above the ground and look upward.
        Vector3 checkOrigin = groundHit.point + Vector3.up * 0.05f;

        // Check all colliders so another obstacle cannot hide a ramp.
        RaycastHit[] hits = Physics.RaycastAll(
            checkOrigin,
            Vector3.up,
            _rampCheckHeight,
            ~0,
            QueryTriggerInteraction.Ignore
        );

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.CompareTag("Ramp"))
            {
                LogRampRejection(hit.collider);
                return true;
            }
        }

        return false;
    }


    private void LogRampRejection(Collider ramp)
    {
        // Log only once per spawn attempt cycle.
        if (_rampDebugLogged)
            return;


        _rampDebugLogged = true;
    }


    public bool SpawnEnemyLoot(Vector3 deathPosition, int amount)
    {
        if (_ammoPrefab == null || amount <= 0)
            return false;

        _rampDebugLogged = false;

        // First try the exact death position.
        for (int attempt = 0; attempt < _attemptPerPickup; attempt++)
        {
            Vector3 candidatePosition = deathPosition;

            if (attempt == 0)
            {
                // Move the loot away from the enemy.
                Vector3 dropDirection = Random.insideUnitSphere;
                dropDirection.y = 0f;
                dropDirection.Normalize();

                candidatePosition += dropDirection * 2f;
            }

            Vector3 rayOrigin = candidatePosition + Vector3.up * _rayHeight;

            int surfaceMask = _groundLayer.value | _obstacleLayer.value;

            if (!Physics.Raycast(
                rayOrigin,
                Vector3.down,
                out RaycastHit hit,
                _raycastDistance,
                surfaceMask,
                QueryTriggerInteraction.Ignore))
            {
                continue;
            }

            candidatePosition = hit.point;

            // Reject positions on or underneath ramps.
            if (IsRampPosition(hit))
                continue;

            // Reject steep surfaces.
            float surfaceAngle = Vector3.Angle(hit.normal, Vector3.up);

            if (surfaceAngle > _maxSlope)
                continue;

            // Reject obstacles.
            if (Physics.CheckSphere(
                candidatePosition,
                _obstacleCheckRadius,
                _obstacleLayer,
                QueryTriggerInteraction.Ignore))
            {
                continue;
            }

            // Reject existing pickups.
            if (Physics.CheckSphere(
                candidatePosition,
                _obstacleCheckRadius,
                _pickupLayer,
                QueryTriggerInteraction.Collide))
            {
                continue;
            }

            // Place the pickup above the ground.
            float verticalOffset = _ammoPrefab.transform.localScale.y / 2f;

            Vector3 spawnPosition = candidatePosition + Vector3.up * verticalOffset;

            GameObject spawnedAmmo = Instantiate(
                _ammoPrefab,
                spawnPosition,
                Quaternion.identity,
                _ammoParent
            );

            if (!spawnedAmmo.TryGetComponent(out AmmoPickup pickup))
            {
                Debug.LogError(
                    "AmmoSpawner: Ammo prefab is missing AmmoPickup component!",
                    spawnedAmmo
                );

                Destroy(spawnedAmmo);
                return false;
            }

            // Assign the exact enemy loot amount.
            pickup.Initialize(amount);

            return true;
        }

        return false;
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            _center,
            new Vector3(
                _spawnAreaSize.x,
                0.1f,
                _spawnAreaSize.y
            )
        );
    }
}
