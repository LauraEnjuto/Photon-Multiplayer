using UnityEngine;

/// <summary>
/// Audio clip with the name used to play it.
/// </summary>
[System.Serializable]
public class Sound
{
    #region Inspector

    [Tooltip("Name used to play the clip from code.")]
    [SerializeField] private string name;

    [Tooltip("Audio clip to play.")]
    [SerializeField] private AudioClip clip;

    [Tooltip("Loudness of this clip, to balance it with the others.")]
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    #endregion

    #region Properties

    public string Name => name;
    public AudioClip Clip => clip;
    public float Volume => volume;

    #endregion
}
