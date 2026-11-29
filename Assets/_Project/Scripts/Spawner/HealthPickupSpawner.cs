using UnityEngine;
using System.Collections;

public class HealthPickupSpawner : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _respawnTime = 10f;

    public void RespawnPickup(GameObject pickup)
    {
        StartCoroutine(RespawnRoutine(pickup));
    }

    private IEnumerator RespawnRoutine(GameObject pickup)
    {
        yield return new WaitForSeconds(_respawnTime);

        pickup.SetActive(true);
    }
}