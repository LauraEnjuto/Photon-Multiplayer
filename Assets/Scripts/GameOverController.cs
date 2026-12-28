using System.Collections.Generic;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Final screen: shows the scores and handles the Title, Replay and Quit buttons.
/// </summary>
public class GameOverController : MonoBehaviour
{
    #region Inspector

    [Header("Button Settings")]
    [Tooltip("Goes back to the title screen.")]
    [SerializeField] private Button titleButton;

    [Tooltip("Starts another match.")]
    [SerializeField] private Button replayButton;

    [Tooltip("Closes the game. Hidden on the web.")]
    [SerializeField] private Button quitButton;

    [Header("Score Settings")]
    [Tooltip("Score of player 1.")]
    [SerializeField] private TMP_Text p1ScoreTMP;

    [Tooltip("Score of player 2.")]
    [SerializeField] private TMP_Text p2ScoreTMP;

    [Tooltip("Score of player 3.")]
    [SerializeField] private TMP_Text p3ScoreTMP;

    [Tooltip("Score of player 4.")]
    [SerializeField] private TMP_Text p4ScoreTMP;

    [Header("Player Name Settings")]
    [Tooltip("Name of player 1.")]
    [SerializeField] private TMP_Text p1NameTMP;

    [Tooltip("Name of player 2.")]
    [SerializeField] private TMP_Text p2NameTMP;

    [Tooltip("Name of player 3.")]
    [SerializeField] private TMP_Text p3NameTMP;

    [Tooltip("Name of player 4.")]
    [SerializeField] private TMP_Text p4NameTMP;

    #endregion

    #region Private Fields

    //Time to hear the button sound before changing the scene
    private const float ButtonDelaySeconds = 0.1f;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        DisplayScores();
        DisplayNames();

        SoundManager.Instance.PlayMusic("TitleTheme");
        titleButton.onClick.AddListener(() => InvokeAfterSound(nameof(ReturnToTitle)));
        replayButton.onClick.AddListener(() => InvokeAfterSound(nameof(Replay)));
        quitButton.onClick.AddListener(() => InvokeAfterSound(nameof(QuitApplication)));

        //A web page can't be closed from the game
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            quitButton.gameObject.SetActive(false);
        }
    }

    #endregion

    #region Private Methods

    private void DisplayScores()
    {
        TMP_Text[] scoreTexts = { p1ScoreTMP, p2ScoreTMP, p3ScoreTMP, p4ScoreTMP };

        foreach (KeyValuePair<int, int> playerScore in ScoreManager.Instance.PlayerScores)
        {
            SetPlayerText(scoreTexts, playerScore.Key, playerScore.Value.ToString());
        }
    }

    private void DisplayNames()
    {
        TMP_Text[] nameTexts = { p1NameTMP, p2NameTMP, p3NameTMP, p4NameTMP };

        foreach (KeyValuePair<int, string> playerName in NamesManager.Instance.PlayerNames)
        {
            SetPlayerText(nameTexts, playerName.Key, playerName.Value);
        }
    }

    private void SetPlayerText(TMP_Text[] playerTexts, int actorNumber, string text)
    {
        if (actorNumber < 1 || actorNumber > playerTexts.Length)
        {
            Debug.LogWarning($"Invalid player number: {actorNumber}");
            return;
        }

        playerTexts[actorNumber - 1].text = text;
    }

    private void InvokeAfterSound(string methodName)
    {
        SoundManager.Instance.PlaySFX("Button");
        Invoke(methodName, ButtonDelaySeconds);
    }

    private void ReturnToTitle()
    {
        LeaveMatch();
        Destroy(ChooseAName.Instance.gameObject);
        Destroy(SoundManager.Instance.gameObject);

        SceneManager.LoadScene("TitleScreen");
    }

    private void Replay()
    {
        bool isSolo = PhotonNetwork.OfflineMode;
        LeaveMatch();

        //The solo mode plays again with the same name
        if (isSolo)
        {
            SoloMode.StartRoom();
            return;
        }

        Destroy(ChooseAName.Instance.gameObject);
        SceneManager.LoadScene("LoadingScene");
    }

    private void LeaveMatch()
    {
        Destroy(ScoreManager.Instance.gameObject);
        Destroy(NamesManager.Instance.gameObject);
        PhotonNetwork.Disconnect();
    }

    private void QuitApplication()
    {
        Application.Quit();
    }

    #endregion
}
