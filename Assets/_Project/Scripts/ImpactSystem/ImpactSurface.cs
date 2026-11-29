using UnityEngine;
using System.Collections;

// Put this on any object that bullets can hit (a wall group, a crate, the enemy).
// It knows which profile it uses, and plays it when a bullet hits.
public class ImpactSurface : MonoBehaviour
{
    [SerializeField] private ImpactProfile _profile;
    [SerializeField] private Transform _impactParent;

    private GenericPool<ParticleSystem> _pool;

    private void Awake()
    {
        if (_profile == null || _impactParent == null)
        {
            Debug.LogError("ImpactSurface: Assign Profile and Impact Parent.", this);
            enabled = false;
            return;
        }

        if (_profile.ImpactParticle == null)
        {
            Debug.LogError("ImpactSurface: Impact Particle is missing from ImpactProfile.", this);
            enabled = false;
            return;
        }

        _pool = new GenericPool<ParticleSystem>(_profile.ImpactParticle, 10, _impactParent);
    }



    public void PlayImpact(Vector3 position, Vector3 normal)
    {
        if (_profile == null)
            return;

        PlayParticle(position, normal);
        PlaySound(position);
    }

    private void PlayParticle(Vector3 position, Vector3 normal)
    {
        ParticleSystem prefab = _profile.ImpactParticle;

        if (prefab == null)
            return;

        Quaternion rotation = normal.sqrMagnitude > 0.0001f
            ? Quaternion.LookRotation(normal)
            : Quaternion.identity;

        ParticleSystem particle = _pool.Get(position, rotation);

        particle.transform.localScale = Vector3.one * _profile.ParticleScale;
        particle.Play();

        StartCoroutine(ReturnParticleToPool(particle));
    }

    private IEnumerator ReturnParticleToPool(ParticleSystem particle)
    {
        while (particle != null && particle.IsAlive(true))
        {
            yield return null;
        }
    }

    private void PlaySound(Vector3 position)
    {
        if (_profile.ImpactSound == null || AudioManager.Instance == null)
            return;

        AudioManager.PlayAt(_profile.ImpactSound, position);
    }
}
