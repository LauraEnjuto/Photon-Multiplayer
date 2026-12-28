using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

/// <summary>
/// Reads the player's name and keeps it between scenes until the game is over.
/// </summary>
public class ChooseAName : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Input field where the player types the name.")]
    [FormerlySerializedAs("nameImput")]
    [SerializeField] private TMP_InputField nameInput;

    #endregion

    #region Properties

    public static ChooseAName Instance { get; private set; }

    public string PlayerName { get; private set; } = "";

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        nameInput.onEndEdit.AddListener(OnInputEndEdit);
    }

    #endregion

    #region Private Methods

    private void OnInputEndEdit(string text)
    {
        //The edit also ends when the player clicks outside the field
        if (!Input.GetKeyDown(KeyCode.Return)) return;

        PlayerName = text;

        if (!SoloMode.IsSelected)
        {
            SceneManager.LoadScene("Lobby");
            return;
        }

        if (string.IsNullOrWhiteSpace(PlayerName)) PlayerName = "Player";

        SoloMode.StartRoom();
    }

    #endregion
}
