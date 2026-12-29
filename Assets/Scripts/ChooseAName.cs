using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using UnityEngine.UI;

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

    [Tooltip("Button that accepts the name.")]
    [SerializeField] private Button continueButton;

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
        continueButton.onClick.AddListener(ConfirmName);
        nameInput.ActivateInputField();
    }

    #endregion

    #region Private Methods

    private void OnInputEndEdit(string text)
    {
        //The edit also ends when the player clicks outside the field
        if (Input.GetKeyDown(KeyCode.Return)) ConfirmName();
    }

    private void ConfirmName()
    {
        SoundManager.Instance.PlaySFX("Button");
        PlayerName = string.IsNullOrWhiteSpace(nameInput.text) ? "Player" : nameInput.text;

        if (SoloMode.IsSelected)
        {
            SoloMode.StartRoom();
            return;
        }

        SceneManager.LoadScene("Lobby");
    }

    #endregion
}
