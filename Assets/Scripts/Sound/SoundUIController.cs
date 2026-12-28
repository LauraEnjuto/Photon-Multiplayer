using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Sound settings panel, opened and closed with Escape.
/// </summary>
public class SoundUIController : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Slider with the music volume.")]
    [FormerlySerializedAs("_musicSlider")]
    [SerializeField] private Slider musicSlider;

    [Tooltip("Slider with the effects volume.")]
    [FormerlySerializedAs("_sfxSlider")]
    [SerializeField] private Slider sfxSlider;

    [Tooltip("Canvas with the settings panel.")]
    [SerializeField] private GameObject soundCanvas;

    #endregion

    #region Unity Lifecycle

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            soundCanvas.SetActive(!soundCanvas.activeSelf);
        }
    }

    #endregion

    #region Public API

    /// <summary>
    /// Mutes or unmutes the music. Called by the music button.
    /// </summary>
    public void ToggleMusic()
    {
        SoundManager.Instance.ToggleMusic();
    }

    /// <summary>
    /// Mutes or unmutes the effects. Called by the effects button.
    /// </summary>
    public void ToggleSFX()
    {
        SoundManager.Instance.ToggleSFX();
    }

    /// <summary>
    /// Applies the music slider. Called when its value changes.
    /// </summary>
    public void MusicVolume()
    {
        SoundManager.Instance.MusicVolume(musicSlider.value);
    }

    /// <summary>
    /// Applies the effects slider. Called when its value changes.
    /// </summary>
    public void SFXVolume()
    {
        SoundManager.Instance.SFXVolume(sfxSlider.value);
    }

    #endregion
}
