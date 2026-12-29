using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Sound settings panel. Opens with the settings button or with Escape.
/// </summary>
public class SoundUIController : MonoBehaviour
{
    #region Inspector

    [Header("Panel")]
    [Tooltip("Panel with the sound settings.")]
    [SerializeField] private GameObject settingsPanel;

    [Tooltip("Button that is always visible and opens the panel.")]
    [SerializeField] private Button settingsButton;

    [Tooltip("Button that closes the panel.")]
    [SerializeField] private Button closeButton;

    [Header("Music")]
    [Tooltip("Slider with the music level.")]
    [SerializeField] private Slider musicSlider;

    [Tooltip("Button that mutes the music.")]
    [SerializeField] private Button musicMuteButton;

    [Header("Effects")]
    [Tooltip("Slider with the effects level.")]
    [FormerlySerializedAs("sfxSlider")]
    [SerializeField] private Slider effectsSlider;

    [Tooltip("Button that mutes the effects.")]
    [SerializeField] private Button effectsMuteButton;

    [Header("Icons")]
    [Tooltip("Icon shown when there is sound.")]
    [SerializeField] private Sprite soundOnSprite;

    [Tooltip("Icon shown when the sound is muted.")]
    [SerializeField] private Sprite soundOffSprite;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        musicSlider.SetValueWithoutNotify(SoundManager.Instance.MusicLevel);
        effectsSlider.SetValueWithoutNotify(SoundManager.Instance.EffectsLevel);

        settingsButton.onClick.AddListener(TogglePanel);
        closeButton.onClick.AddListener(TogglePanel);
        musicSlider.onValueChanged.AddListener(ChangeMusicLevel);
        effectsSlider.onValueChanged.AddListener(ChangeEffectsLevel);
        musicMuteButton.onClick.AddListener(ToggleMusic);
        effectsMuteButton.onClick.AddListener(ToggleEffects);

        UpdateIcons();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) TogglePanel();
    }

    #endregion

    #region Private Methods

    private void TogglePanel()
    {
        settingsPanel.SetActive(!settingsPanel.activeSelf);
        SoundManager.Instance.PlaySFX("Button");
    }

    private void ChangeMusicLevel(float level)
    {
        SoundManager.Instance.SetMusicLevel(level);
        UpdateIcons();
    }

    private void ChangeEffectsLevel(float level)
    {
        SoundManager.Instance.SetEffectsLevel(level);
        UpdateIcons();
    }

    private void ToggleMusic()
    {
        SoundManager.Instance.ToggleMusic();
        UpdateIcons();
    }

    private void ToggleEffects()
    {
        SoundManager.Instance.ToggleEffects();
        SoundManager.Instance.PlaySFX("Button");
        UpdateIcons();
    }

    private void UpdateIcons()
    {
        bool isMusicSilent = SoundManager.Instance.IsMusicMuted || musicSlider.value <= 0f;
        bool areEffectsSilent = SoundManager.Instance.AreEffectsMuted || effectsSlider.value <= 0f;

        musicMuteButton.image.sprite = isMusicSilent ? soundOffSprite : soundOnSprite;
        effectsMuteButton.image.sprite = areEffectsSilent ? soundOffSprite : soundOnSprite;
    }

    #endregion
}
