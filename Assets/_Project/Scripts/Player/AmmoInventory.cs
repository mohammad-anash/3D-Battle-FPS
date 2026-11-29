using System;
using UnityEngine;

public class AmmoInventory : MonoBehaviour
{
  [Header("Ammo Settings")]
  [SerializeField, Min(1)] private int _startAmmo = 60;

  private int _currentAmmo;

  public int CurrentAmmo => _currentAmmo;
  public bool HasAmmo => _currentAmmo > 0;

  public event Action<int> OnAmmoChanged;

  private void Awake()
  {
    _currentAmmo = _startAmmo;
  }

  private void Start()
  {
    OnAmmoChanged?.Invoke(_currentAmmo);
  }

  public int AddAmmo(int amount)
  {
    if (amount <= 0)
      return 0;

    _currentAmmo += amount;
    OnAmmoChanged?.Invoke(_currentAmmo);

    return amount;
  }

  public bool TryUseAmmo(int amount)
  {
    if (amount <= 0 || _currentAmmo < amount)
      return false;

    _currentAmmo -= amount;
    OnAmmoChanged?.Invoke(_currentAmmo);

    return true;
  }

  public void ResetAmmo()
  {
    _currentAmmo = _startAmmo;
    OnAmmoChanged?.Invoke(_currentAmmo);
  }
}
