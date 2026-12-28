using System.Text;
using Photon.Pun;
using TMPro;
using UnityEngine;

/// <summary>
/// Live list with the scores of the player and the bots. Only visible in the solo mode.
/// </summary>
public class SoloScoreboard : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Text that shows one line per player.")]
    [SerializeField] private TMP_Text scoreboardText;

    #endregion

    #region Unity Lifecycle

    private void OnEnable()
    {
        scoreboardText.text = "";
        ScoreManager.OnScoreChanged += Refresh;
    }

    private void OnDisable()
    {
        ScoreManager.OnScoreChanged -= Refresh;
    }

    #endregion

    #region Private Methods

    private void Refresh()
    {
        if (!PhotonNetwork.OfflineMode) return;

        StringBuilder scoreLines = new StringBuilder();

        for (int actorNumber = 1; actorNumber <= SoloMode.BotCount + 1; actorNumber++)
        {
            if (!ScoreManager.Instance.PlayerScores.ContainsKey(actorNumber)) continue;

            string playerName = NamesManager.Instance.GetPlayerName(actorNumber);
            scoreLines.AppendLine($"{playerName}  {ScoreManager.Instance.GetPlayerScore(actorNumber)}");
        }

        scoreboardText.text = scoreLines.ToString();
    }

    #endregion
}
