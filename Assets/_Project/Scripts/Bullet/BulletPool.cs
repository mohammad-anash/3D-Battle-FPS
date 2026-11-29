using UnityEngine;

public class BulletPool : MonoBehaviour
{
    [Header("BulletPool Settings")]
    [SerializeField] private Bullet _bulletPrefab;
    [SerializeField] private Transform _bulletManager;
    [SerializeField, Min(0)] private int _size = 100;

    private GenericPool<Bullet> _pool;

    private void Awake()
    {
        if (_bulletPrefab == null || _bulletManager == null)
        {
            Debug.LogError("BulletPool: Assign Bullet Prefab and Bullet Manager.", this);
            return;
        }

        _pool = new GenericPool<Bullet>(_bulletPrefab, _size, _bulletManager);
    }

    public Bullet FireBullet(Vector3 position, Quaternion rotation)
    {
        if (_pool == null)
            return null;

        // The pool moves the bullet BEFORE it turns it on
        Bullet bullet = _pool.Get(position, rotation);
        bullet.SetPool(_pool);

        return bullet;
    }
}