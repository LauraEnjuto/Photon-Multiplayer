using Photon.Pun;
using TMPro;
using UnityEngine;

/// <summary>
/// Counts the coins collected by a player and removes them from the game.
/// </summary>
public class ScoreCounter : MonoBehaviour
{
    #region Private Fields

    private int currentScore;
    private TMP_Text scoreText;
    private TMP_Text playerNameText;
    private PhotonView view;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        view = GetComponent<PhotonView>();

        //The player is created at runtime, so the scene texts can't be set in the inspector
        scoreText = GameObject.FindGameObjectWithTag("Score").GetComponent<TMP_Text>();
        playerNameText = GameObject.FindGameObjectWithTag("PlayerNum").GetComponent<TMP_Text>();
    }

    private void Start()
    {
        if (!view.IsMine) return;

        string playerName = ChooseAName.Instance.PlayerName;
        playerNameText.text = playerName;

        NamesManager.Instance.UpdatePlayerName(view.Owner.ActorNumber, playerName);
        ScoreManager.Instance.UpdatePlayerScore(view.Owner.ActorNumber, currentScore);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            Collect(other, 1);
        }
        else if (other.CompareTag("BigCoin"))
        {
            Collect(other, 5);
        }
    }

    #endregion

    #region Private Methods

    private void Collect(Collider coin, int points)
    {
        //Every client detects the collision, so all the players see the effects
        CoinEffects.Instance.Play(coin.bounds.center, points);

        if (view.IsMine)
        {
            SoundManager.Instance.PlaySFX("Coin");
            AddScore(points);
        }

        //The master client destroys the coin for all the players
        if (PhotonNetwork.IsMasterClient)
        {
            PhotonNetwork.Destroy(coin.gameObject);
        }
    }

    private void AddScore(int points)
    {
        currentScore += points;
        scoreText.text = currentScore.ToString();
        ScoreManager.Instance.UpdatePlayerScore(view.Owner.ActorNumber, currentScore);
    }

    #endregion
}
