using UnityEngine;
using UnityEngine.Audio;

// Data only: one asset is one sound (for example "Player Shoot" or "Flesh Hurt").
[CreateAssetMenu(fileName = "Sound", menuName = "Data/Sound")]
public class SoundData : ScriptableObject
{
    [Header("Clips")]
    [Tooltip("One of these is picked at random each time.")]
    [SerializeField] private AudioClip[] _clips;

    [Header("Volume and Pitch")]
    [SerializeField, Range(0f, 1f)] private float _volume = 1f;
    [SerializeField, Range(0f, 0.3f)] private float _pitchVariation = 0.05f;

    [Header("World Sound")]
    [Tooltip("On: the sound comes from a place in the world. Off: it plays everywhere (UI, your own gun).")]
    [SerializeField] private bool _is3D;
    [SerializeField, Min(1f)] private float _maxDistance = 40f;

    [Header("Limits")]
    [Tooltip("Smallest time between two plays of this sound. Stops spam.")]
    [SerializeField, Min(0f)] private float _minInterval = 0.05f;
    [Tooltip("On: the sound still plays while the game is paused (menu clicks).")]
    [SerializeField] private bool _playWhenPaused;

    [Header("Optional")]
    [SerializeField] private AudioMixerGroup _mixerGroup;

    public float Volume => _volume;
    public float PitchVariation => _pitchVariation;
    public bool Is3D => _is3D;
    public float MaxDistance => _maxDistance;
    public float MinInterval => _minInterval;
    public bool PlayWhenPaused => _playWhenPaused;
    public AudioMixerGroup MixerGroup => _mixerGroup;

    public AudioClip GetRandomClip()
    {
        if (_clips == null || _clips.Length == 0)
            return null;

        return _clips[Random.Range(0, _clips.Length)];
    }
}