using System;
using System.Collections;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [Header("Health PickUp Settings")]
    [SerializeField, Min(0)] private int _healthPickUp = 30;
    [SerializeField] private HealthPickupSpawner _pickupSpawner;
    [SerializeField] private Health _playerHealth;

    private int _waitDuration = 20;


    private void Awake()
    {
        if (_playerHealth == null || _pickupSpawner == null)
        {
            Debug.LogWarning("Please Assign Health Component", this);
        }
    }


    private IEnumerator RespawnPickup()
    {
        yield return new WaitForSeconds(_waitDuration);

        gameObject.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (_playerHealth.Heal(_healthPickUp))
            {
                _pickupSpawner.RespawnPickup(gameObject);
                gameObject.SetActive(false);
            }
        }
    }
}