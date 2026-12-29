using System;
using UnityEngine;

/// <summary>
/// Plays the music and the sound effects. It stays alive between scenes.
/// </summary>
public class SoundManager : MonoBehaviour
{
    #region Inspector

    [Header("Sounds")]
    [Tooltip("Music tracks.")]
    [SerializeField] private Sound[] musicSounds;

    [Tooltip("Main sound effects.")]
    [SerializeField] private Sound[] sfxSounds;

    [Tooltip("Voices and other secondary effects.")]
    [SerializeField] private Sound[] sfxSounds2;

    [Tooltip("Footstep sounds.")]
    [SerializeField] private Sound[] stepsSounds;

    [Header("Audio Sources")]
    [Tooltip("Plays the music.")]
    [SerializeField] private AudioSource musicSource;

    [Tooltip("Plays the main sound effects.")]
    [SerializeField] private AudioSource sfxSource;

    [Tooltip("Plays the secondary effects.")]
    [SerializeField] private AudioSource sfxSource2;

    [Tooltip("Plays the footsteps.")]
    [SerializeField] private AudioSource stepsSource;

    #endregion

    #region Private Fields

    private const string MusicLevelKey = "MusicLevel";
    private const string EffectsLevelKey = "EffectsLevel";
    private const float DefaultMusicLevel = 0.5f;
    private const float DefaultEffectsLevel = 0.7f;

    private float currentTrackVolume = 1f;

    #endregion

    #region Properties

    public static SoundManager Instance { get; private set; }

    public AudioSource MusicSource => musicSource;
    public AudioSource SfxSource => sfxSource;
    public AudioSource SfxSource2 => sfxSource2;
    public AudioSource StepsSource => stepsSource;

    //Position of the volume sliders, from 0 to 1
    public float MusicLevel { get; private set; }
    public float EffectsLevel { get; private set; }

    public bool IsMusicMuted => musicSource.mute;
    public bool AreEffectsMuted => sfxSource.mute;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        //The title screen has its own copy, but the first one is still alive
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        MusicLevel = PlayerPrefs.GetFloat(MusicLevelKey, DefaultMusicLevel);
        EffectsLevel = PlayerPrefs.GetFloat(EffectsLevelKey, DefaultEffectsLevel);
        ApplyLevels();
    }

    #endregion

    #region Public API

    /// <summary>
    /// Plays a music track in a loop. It doesn't restart if it is already playing.
    /// </summary>
    public void PlayMusic(string soundName)
    {
        Sound track = FindSound(musicSounds, soundName);
        if (track == null) return;
        if (musicSource.isPlaying && musicSource.clip == track.Clip) return;

        currentTrackVolume = track.Volume;
        ApplyLevels();

        musicSource.clip = track.Clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    /// <summary>
    /// Plays a main sound effect once.
    /// </summary>
    public void PlaySFX(string soundName)
    {
        PlayOnce(sfxSource, sfxSounds, soundName);
    }

    /// <summary>
    /// Plays a secondary sound effect once.
    /// </summary>
    public void PlaySFX2(string soundName)
    {
        PlayOnce(sfxSource2, sfxSounds2, soundName);
    }

    /// <summary>
    /// Plays a footstep sound once.
    /// </summary>
    public void PlaySteps(string soundName)
    {
        PlayOnce(stepsSource, stepsSounds, soundName);
    }

    /// <summary>
    /// Mutes or unmutes the music.
    /// </summary>
    public void ToggleMusic()
    {
        musicSource.mute = !musicSource.mute;
    }

    /// <summary>
    /// Mutes or unmutes the effects, the voices and the steps.
    /// </summary>
    public void ToggleEffects()
    {
        SetEffectsMuted(!sfxSource.mute);
    }

    /// <summary>
    /// Changes and saves the music level. Also unmutes the music.
    /// </summary>
    public void SetMusicLevel(float level)
    {
        MusicLevel = level;
        PlayerPrefs.SetFloat(MusicLevelKey, level);
        musicSource.mute = false;
        ApplyLevels();
    }

    /// <summary>
    /// Changes and saves the effects level. Also unmutes the effects.
    /// </summary>
    public void SetEffectsLevel(float level)
    {
        EffectsLevel = level;
        PlayerPrefs.SetFloat(EffectsLevelKey, level);
        SetEffectsMuted(false);
        ApplyLevels();
    }

    #endregion

    #region Private Methods

    private void SetEffectsMuted(bool isMuted)
    {
        sfxSource.mute = isMuted;
        sfxSource2.mute = isMuted;
        stepsSource.mute = isMuted;
    }

    //The level is squared because the ear notices small changes more when it is quiet
    private void ApplyLevels()
    {
        float effectsVolume = EffectsLevel * EffectsLevel;

        musicSource.volume = MusicLevel * MusicLevel * currentTrackVolume;
        sfxSource.volume = effectsVolume;
        sfxSource2.volume = effectsVolume;
        stepsSource.volume = effectsVolume;
    }

    private void PlayOnce(AudioSource source, Sound[] sounds, string soundName)
    {
        Sound sound = FindSound(sounds, soundName);

        if (sound != null) source.PlayOneShot(sound.Clip, sound.Volume);
    }

    private Sound FindSound(Sound[] sounds, string soundName)
    {
        Sound sound = Array.Find(sounds, candidate => candidate.Name == soundName);

        if (sound == null) Debug.LogWarning($"Sound not found: {soundName}");

        return sound;
    }

    #endregion
}
