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
        DisplayResults();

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

    //The actor numbers can be higher than 4, so each player takes the next free row
    private void DisplayResults()
    {
        TMP_Text[] nameTexts = { p1NameTMP, p2NameTMP, p3NameTMP, p4NameTMP };
        TMP_Text[] scoreTexts = { p1ScoreTMP, p2ScoreTMP, p3ScoreTMP, p4ScoreTMP };

        List<int> actorNumbers = new List<int>(ScoreManager.Instance.PlayerScores.Keys);
        actorNumbers.Sort();

        int rowCount = Mathf.Min(actorNumbers.Count, nameTexts.Length);

        for (int row = 0; row < rowCount; row++)
        {
            nameTexts[row].text = NamesManager.Instance.GetPlayerName(actorNumbers[row]);
            scoreTexts[row].text = ScoreManager.Instance.GetPlayerScore(actorNumbers[row]).ToString();
        }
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
