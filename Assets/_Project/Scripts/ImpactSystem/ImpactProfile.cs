using UnityEngine;

// Data only: what an impact on one kind of surface looks and sounds like.
[CreateAssetMenu(fileName = "ImpactProfile", menuName = "Data/ImpactProfile")]
public class ImpactProfile : ScriptableObject
{
    [Header("Particle")]
    [SerializeField] private ParticleSystem _impactParticle;
    [SerializeField, Min(0.01f)] private float _particleScale = 1f;

    [Header("Audio")]
    [SerializeField] private SoundData _impactSound;

    public ParticleSystem ImpactParticle => _impactParticle;
    public float ParticleScale => _particleScale;
    public SoundData ImpactSound => _impactSound;
}
