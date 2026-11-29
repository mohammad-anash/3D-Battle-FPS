using System.Collections.Generic;
using UnityEngine;

// One of these per scene. It plays any SoundData, so a new sound needs no new code.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Pool")]
    [SerializeField, Min(1)] private int _sourceCount = 16;

    private AudioSource[] _sources;
    private int _nextIndex;

    // When each sound was last played. It lives here, not in the asset,
    // because data in an asset can survive between Play sessions.
    private readonly Dictionary<SoundData, float> _lastPlayTimes = new Dictionary<SoundData, float>();

    // With Fast Play, statics keep their old value
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CreateSources();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // A sound with no place: UI clicks, your own gun, pickups
    public static void Play(SoundData sound)
    {
        if (Instance != null)
            Instance.PlayInternal(sound, Vector3.zero, false);
    }

    // A sound at a place in the world: enemy shots, impacts, footsteps
    public static void PlayAt(SoundData sound, Vector3 position)
    {
        if (Instance != null)
            Instance.PlayInternal(sound, position, true);
    }

    private void PlayInternal(SoundData sound, Vector3 position, bool hasPosition)
    {
        if (sound == null)
            return;

        AudioClip clip = sound.GetRandomClip();

        if (clip == null || IsOnCooldown(sound))
            return;

        AudioSource source = GetSource();

        bool playsInWorld = hasPosition && sound.Is3D;

        source.transform.position = playsInWorld ? position : transform.position;
        source.spatialBlend = playsInWorld ? 1f : 0f;
        source.maxDistance = sound.MaxDistance;
        source.outputAudioMixerGroup = sound.MixerGroup;
        source.ignoreListenerPause = sound.PlayWhenPaused;
        source.volume = sound.Volume;
        source.pitch = 1f + Random.Range(-sound.PitchVariation, sound.PitchVariation);
        source.clip = clip;
        source.Play();
    }

    private bool IsOnCooldown(SoundData sound)
    {
        if (sound.MinInterval <= 0f)
            return false;

        // Unscaled time, so menu sounds still work while the game is paused
        float now = Time.unscaledTime;

        if (_lastPlayTimes.TryGetValue(sound, out float lastTime) &&
            now - lastTime < sound.MinInterval)
        {
            return true;
        }

        _lastPlayTimes[sound] = now;
        return false;
    }

    private AudioSource GetSource()
    {
        // Take a free source first
        for (int i = 0; i < _sources.Length; i++)
        {
            int index = (_nextIndex + i) % _sources.Length;

            if (!_sources[index].isPlaying)
            {
                _nextIndex = (index + 1) % _sources.Length;
                return _sources[index];
            }
        }

        // All are busy, so reuse the oldest one
        AudioSource oldest = _sources[_nextIndex];
        _nextIndex = (_nextIndex + 1) % _sources.Length;

        return oldest;
    }

    private void CreateSources()
    {
        _sources = new AudioSource[_sourceCount];

        for (int i = 0; i < _sources.Length; i++)
        {
            GameObject sourceObject = new GameObject($"Sound_{i}");
            sourceObject.transform.SetParent(transform);

            AudioSource source = sourceObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.minDistance = 2f;
            source.rolloffMode = AudioRolloffMode.Linear;

            _sources[i] = source;
        }
    }
}