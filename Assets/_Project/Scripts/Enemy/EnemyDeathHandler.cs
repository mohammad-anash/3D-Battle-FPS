using UnityEngine;
using UnityEngine.AI;
using DG.Tweening;
using System.Collections;

public class EnemyDeathHandler : MonoBehaviour
{
    [Header("Enemy References")]
    [SerializeField] private EnemyBlackboard _board;
    [SerializeField] private Collider[] _colliders;
    [SerializeField] private GameObject _visualObject;
    [SerializeField] private Health _enemyHealth;
    [SerializeField] private AmmoSpawner _ammoSpawner;

    [SerializeField] private GameObject _enemyGun;
    [SerializeField] private GameObject _enemySlider;

    [Header("Death Settings")]
    [SerializeField, Min(0f)] private float _shrinkDuration = 0.5f;
    [SerializeField, Min(0f)] private float _respawnDelay = 5f;

    [Header("Spawn Settings")]
    [SerializeField] private Transform _spawnPosition;

    private bool _isDead;
    private Vector3 _originalScale;
    private Vector3 _originalLocalPosition;
    private Tween _scaleAnim;
    private float _deathTimer;
    private Coroutine _respawnCoroutine;

    private void Awake()
    {
        if (Validate())
        {
            Debug.LogError("EnemyDeathHandler: Assign all references correctly.", this);
            enabled = false;
            return;
        }

        _originalScale = _visualObject.transform.localScale;
        _originalLocalPosition = _visualObject.transform.localPosition;
    }

    private void OnEnable()
    {
        if (_enemyHealth != null)
            _enemyHealth.OnDied += HandleEnemyDeath;
    }

    private void OnDisable()
    {
        if (_enemyHealth != null)
            _enemyHealth.OnDied -= HandleEnemyDeath;
    }

    public void HandleEnemyDeath()
    {
        if (_isDead)
            return;

        _isDead = true;
        _deathTimer = Time.time;

        // Tell the entire AI system the enemy is dead in one line!
        _board.IsDead = true;

        // Capture loot information directly from the Blackboard
        int remainingAmmo = _board.CurrentAmmo;
        int droppedAmmo = Mathf.Max(5, remainingAmmo / 2);
        Vector3 deathPosition = transform.position;

        // Drop enemy ammunition
        _ammoSpawner.SpawnEnemyLoot(deathPosition, droppedAmmo);

        _enemyGun.SetActive(false);
        _enemySlider.SetActive(false);

        // Stop navigation via Blackboard's Agent
        NavMeshAgent agent = _board.Agent;
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        // Disable enemy colliders
        ToggleCollider(false);

        // Death animation
        _scaleAnim?.Kill();

        Sequence deathSequence = DOTween.Sequence();

        deathSequence.Append(
            _visualObject.transform
                .DOLocalRotate(new Vector3(90f, 0f, 0f), 0.3f)
                .SetEase(Ease.OutQuad)
        );

        deathSequence.Append(
            _visualObject.transform
                .DOScale(Vector3.zero, _shrinkDuration)
                .SetEase(Ease.InBack)
        );

        _scaleAnim = deathSequence.OnComplete(() =>
        {
            _visualObject.SetActive(false);
        });

        _respawnCoroutine = StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        float remainingTime = _respawnDelay - (Time.time - _deathTimer);

        if (remainingTime > 0f)
            yield return new WaitForSeconds(remainingTime);

        NavMeshAgent agent = _board.Agent;

        // Disable agent before teleporting
        if (agent != null)
            agent.enabled = false;

        transform.SetPositionAndRotation(
            _spawnPosition.position,
            _spawnPosition.rotation
        );

        // Restore visuals
        _visualObject.transform.localPosition = _originalLocalPosition;
        _visualObject.transform.localRotation = Quaternion.identity;
        _visualObject.transform.localScale = _originalScale;
        _visualObject.SetActive(true);

        // Restore NavMeshAgent
        if (agent != null)
        {
            agent.enabled = true;
            agent.Warp(_spawnPosition.position);
            agent.isStopped = false;
            agent.ResetPath();
        }

        // Reset health and ammunition
        _enemyHealth.ResetHealth();
        _board.AmmoInventory.ResetAmmo();

        // Restore colliders & weapon visuals
        ToggleCollider(true);
        _enemyGun.SetActive(true);
        _enemySlider.SetActive(true);

        // Automatically resets all AI modules subscribed to OnRespawned!
        _board.TriggerRespawnReset();

        _isDead = false;
        _respawnCoroutine = null;
    }

    private void ToggleCollider(bool enable)
    {
        foreach (Collider col in _colliders)
        {
            col.enabled = enable;
        }
    }

    private bool Validate()
    {
        if (_board == null ||
            _colliders == null ||
            _colliders.Length == 0 ||
            _visualObject == null ||
            _spawnPosition == null ||
            _enemyHealth == null ||
            _enemyGun == null ||
            _enemySlider == null ||
            _ammoSpawner == null)
        {
            return true;
        }

        foreach (Collider col in _colliders)
        {
            if (col == null)
                return true;
        }

        return false;
    }

    private void OnDestroy()
    {
        _scaleAnim?.Kill();
    }
}
