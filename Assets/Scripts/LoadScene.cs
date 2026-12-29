using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Title screen: plays its music and starts the online mode.
/// </summary>
public class LoadScene : MonoBehaviour
{
    #region Inspector

    [Header("Scene Settings")]
    [Tooltip("Name of the scene to open.")]
    [SerializeField] private string nextSceneName;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        SoundManager.Instance.PlayMusic("TitleTheme");
    }

    #endregion

    #region Public API

    /// <summary>
    /// Opens the online mode. Called by the Play with friends button.
    /// </summary>
    public void LoadNextScene()
    {
        SoundManager.Instance.PlaySFX("Button");
        SceneManager.LoadScene(nextSceneName);
    }

    #endregion
}
