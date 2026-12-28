using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Title screen: opens the next scene when the player presses Enter.
/// </summary>
public class LoadScene : MonoBehaviour
{
    #region Inspector

    [Header("Scene Settings")]
    [Tooltip("Name of the scene to open.")]
    [SerializeField] private string nextSceneName;

    #endregion

    #region Private Fields

    private const float LoadDelaySeconds = 0.2f;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        SoundManager.Instance.PlayMusic("TitleTheme");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            Invoke(nameof(LoadNextScene), LoadDelaySeconds);
        }
    }

    #endregion

    #region Private Methods

    private void LoadNextScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }

    #endregion
}
