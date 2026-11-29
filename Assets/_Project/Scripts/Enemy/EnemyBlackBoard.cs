using System;
using UnityEngine;
using UnityEngine.AI;

public class EnemyBlackboard : MonoBehaviour
{
    [Header("Core Target References (Assign Once)")]
    [SerializeField] private Transform _player;
    [SerializeField] private Transform _playerChestPoint;
    [SerializeField] private Health _playerHealth;

    [Header("Enemy Components (Assign Once)")]
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private AmmoInventory _ammoInventory;

    // --- Core References ---
    public Transform Player => _player;
    public Transform PlayerChestPoint => _playerChestPoint != null ? _playerChestPoint : _player;
    public Health PlayerHealth => _playerHealth;
    public NavMeshAgent Agent => _agent;
    public AmmoInventory AmmoInventory => _ammoInventory;

    // --- Validation & Computed Facts ---
    public bool IsValid { get; private set; }
    public bool IsPlayerAlive => IsValid && _playerHealth.CurrentHealth > 0;
    public bool HasAmmo => IsValid && _ammoInventory.HasAmmo;
    public int CurrentAmmo => IsValid ? _ammoInventory.CurrentAmmo : 0;

    // --- Live Shared Blackboard Facts ---
    public bool IsDead { get; set; }
    public bool CanSeePlayer { get; set; }
    public bool HasAmmoTarget { get; set; }
    public Vector3 AmmoTargetPosition { get; set; }

    // --- Lifecycle Event ---
    public event Action OnRespawned;

    private void Awake()
    {
        // Auto-fill local components if left empty in the Inspector
        if (_agent == null)
            _agent = GetComponent<NavMeshAgent>();

        if (_ammoInventory == null)
            _ammoInventory = GetComponentInChildren<AmmoInventory>();

        if (_player != null && _playerHealth == null)
            _playerHealth = _player.GetComponent<Health>();

        // Silent validation: disable quietly if any required object is unassigned
        if (_player == null ||
            _playerHealth == null ||
            _agent == null ||
            _ammoInventory == null)
        {
            IsValid = false;
            enabled = false;
            return;
        }

        IsValid = true;
    }

    public void TriggerRespawnReset()
    {
        IsDead = false;
        CanSeePlayer = false;
        HasAmmoTarget = false;
        AmmoTargetPosition = Vector3.zero;

        OnRespawned?.Invoke();
    }
}
