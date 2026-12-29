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

    #region Properties

    public static SoundManager Instance { get; private set; }

    public AudioSource MusicSource => musicSource;
    public AudioSource SfxSource => sfxSource;
    public AudioSource SfxSource2 => sfxSource2;
    public AudioSource StepsSource => stepsSource;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    #endregion

    #region Public API

    /// <summary>
    /// Plays a music track in a loop.
    /// </summary>
    public void PlayMusic(string soundName)
    {
        AudioClip clip = FindClip(musicSounds, soundName);
        if (clip == null) return;

        musicSource.clip = clip;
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
    /// Mutes or unmutes the music and the voices.
    /// </summary>
    public void ToggleMusic()
    {
        musicSource.mute = !musicSource.mute;
        sfxSource2.mute = musicSource.mute;
    }

    /// <summary>
    /// Mutes or unmutes the sound effects.
    /// </summary>
    public void ToggleSFX()
    {
        sfxSource.mute = !sfxSource.mute;
        stepsSource.mute = !stepsSource.mute;
    }

    /// <summary>
    /// Changes the volume of the effects. The steps are always quieter.
    /// </summary>
    public void SFXVolume(float volume)
    {
        sfxSource.volume = volume;
        stepsSource.volume = volume - 0.25f;
    }

    /// <summary>
    /// Changes the volume of the music.
    /// </summary>
    public void MusicVolume(float volume)
    {
        musicSource.volume = volume;
    }

    #endregion

    #region Private Methods

    private void PlayOnce(AudioSource source, Sound[] sounds, string soundName)
    {
        AudioClip clip = FindClip(sounds, soundName);

        if (clip != null) source.PlayOneShot(clip);
    }

    private AudioClip FindClip(Sound[] sounds, string soundName)
    {
        Sound sound = Array.Find(sounds, candidate => candidate.Name == soundName);

        if (sound == null)
        {
            Debug.LogWarning($"Sound not found: {soundName}");
            return null;
        }

        return sound.Clip;
    }

    #endregion
}
