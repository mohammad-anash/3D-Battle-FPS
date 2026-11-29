using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour, IBulletOwner
{
    [Header("References")]
    [SerializeField] private BulletPool _bulletPool;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private AmmoInventory _playerAmmo;
    [SerializeField] private WeaponRecoil _weaponRecoil;
    [SerializeField] private CrosshairUI _aimSystem;
    [SerializeField] private SoundData _playGunShot;
    [SerializeField] private SoundData _playEmptyGunSound;

    [Header("Effects")]
    [SerializeField] private ParticleSystem _muzzleFlash;

    [Header("Shooting Settings")]
    [SerializeField, Min(0.01f)] private float _fireInterval = 0.05f;

    private float _timer;

    // Raised every time a bullet leaves the gun
    public event Action ShotFired;

    // Raised when one of our bullets damages something. true means it was a kill.
    public event Action<bool> HitConfirmed;

    private bool HasInvalidSetup =>
        _bulletPool == null ||
        _firePoint == null ||
        _playerAmmo == null ||
        _weaponRecoil == null ||
        _playGunShot == null ||
        _playEmptyGunSound == null ||
        _aimSystem == null;

    private void Awake()
    {
        if (HasInvalidSetup)
            Debug.LogError("PlayerShooting: Assign all references!", this);
    }

    private void LateUpdate()
    {
        if (HasInvalidSetup)
            return;

        _timer += Time.deltaTime;

        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        if (Mouse.current == null)
            return;

        if (_playerAmmo.CurrentAmmo <= 0)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
                AudioManager.Play(_playEmptyGunSound);
            return;
        }

        bool isMouseShooting = Mouse.current != null && Mouse.current.leftButton.isPressed;
        bool isKeyShooting = Keyboard.current != null && Keyboard.current.fKey.isPressed;

        if (isMouseShooting || isKeyShooting)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (_timer < _fireInterval)
            return;

        if (!_playerAmmo.TryUseAmmo(1))
            return;

        Vector3 direction = (_aimSystem.AimTargetPosition - _firePoint.position).normalized;

        // Convert direction into rotation
        Quaternion bulletRotation = Quaternion.LookRotation(direction);

        Bullet bullet = _bulletPool.FireBullet(
            _firePoint.position,
            bulletRotation
        );

        if (bullet == null)
        {
            // The pool was empty, so give the bullet back
            _playerAmmo.AddAmmo(1);
            return;
        }

        if (bullet.TryGetComponent(out Bullet bulletScript))
            bulletScript.SetOwner(this);

        PlayMuzzleFlash();
        AudioManager.Play(_playGunShot);
        _weaponRecoil.ApplyRecoil();

        _timer = 0f;

        ShotFired?.Invoke();
    }

    private void PlayMuzzleFlash()
    {
        if (_muzzleFlash == null)
            return;

        _muzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        _muzzleFlash.Play();
    }

    // Called by our bullets
    public void OnBulletHit(bool isKill)
    {
        HitConfirmed?.Invoke(isKill);
    }
}
