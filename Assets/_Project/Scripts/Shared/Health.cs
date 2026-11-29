using UnityEngine;
using System;
using System.Collections;


public class Health : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField, Min(1)] private int _maxHealth = 100;

    [SerializeField] private SoundData _deathData;
    [SerializeField] private SoundData _bulletHitSound;

    private int _currentHealth;

    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;

    private bool _isInvulnerable;
    private bool _isDead;

    public event Action OnDied;
    public event Action<int> OnDamaged;
    public event Action<float, Vector3> OnDirectionalDamage;
    public event Action<int, int> OnHealthChanged;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }


    public void TakeDamage(int dmg, Vector3 sourcePosition)
    {
        if (_isDead) return;

        if (_currentHealth <= 0 || _isInvulnerable)
            return;

        _currentHealth -= dmg;
        _currentHealth = Mathf.Max(0, _currentHealth);

        OnDamaged?.Invoke(dmg);
        OnDirectionalDamage?.Invoke(dmg, sourcePosition);
        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        AudioManager.PlayAt(_bulletHitSound, sourcePosition);

        if (_currentHealth == 0)
        {
            _isDead = true;
            Death(sourcePosition);
        }
    }

    public bool Heal(int amount)
    {
        if (_isDead) return false;

        if (amount <= 0 || _currentHealth >= _maxHealth)
            return false;

        _currentHealth = Mathf.Min(_currentHealth + amount, _maxHealth);

        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);

        return true;
    }

    public void ResetHealth()
    {

        _currentHealth = _maxHealth;

        _isDead = false;

        OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    public void EnableInvulnerability(float duration)
    {
        StartCoroutine(InvulnerabilityRoutine(duration));
    }

    private IEnumerator InvulnerabilityRoutine(float duration)
    {
        _isInvulnerable = true;

        yield return new WaitForSeconds(duration);

        _isInvulnerable = false;
    }

    private void Death(Vector3 position)
    {
        OnDied?.Invoke();

        AudioManager.PlayAt(_deathData, position);
    }
}