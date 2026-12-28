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

    #endregion

    #region Properties

    public string Name => name;
    public AudioClip Clip => clip;

    #endregion
}
