using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField, Min(0)] private int _minAmmo = 10;
    [SerializeField, Min(0)] private int _maxAmmo = 40;
    [SerializeField] private SoundData _ammoPickSound;


    private int _currentAmmo;
    private bool _hasCustomAmmo;

    public static event System.Action<int> OnAmmoCollected;

    private void Awake()
    {
        if (_minAmmo > _maxAmmo)
        {
            Debug.LogError("AmmoPickup: Minimum ammo cannot exceed maximum ammo.", this);
            enabled = false;
        }
    }

    private void Start()
    {
        if (!_hasCustomAmmo)
            _currentAmmo = Random.Range(_minAmmo, _maxAmmo + 1);
    }

    public void Initialize(int amount)
    {
        _currentAmmo = Mathf.Max(0, amount);
        _hasCustomAmmo = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Player pickup
        if (other.CompareTag("Player"))
        {
            AmmoInventory playerAmmo = other.GetComponentInParent<AmmoInventory>();

            if (playerAmmo == null)
                return;

            playerAmmo.AddAmmo(_currentAmmo);

            AudioManager.Play(_ammoPickSound);

            OnAmmoCollected?.Invoke(_currentAmmo);

            Destroy(gameObject);
            return;
        }

        // Enemy pickup
        EnemyAmmoSeeking ammoSeeking = other.GetComponentInParent<EnemyAmmoSeeking>();

        if (ammoSeeking == null)
            return;

        if (!ammoSeeking.TryCollectAmmo(_currentAmmo))
            return;

        AudioManager.Play(_ammoPickSound);

        Destroy(gameObject);
    }
}
