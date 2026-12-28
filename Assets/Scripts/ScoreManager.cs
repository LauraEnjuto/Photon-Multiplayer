using System;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

/// <summary>
/// Keeps the score of every player, by actor number, until the final screen.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    #region Private Fields

    private readonly Dictionary<int, int> playerScores = new Dictionary<int, int>();
    private PhotonView view;

    #endregion

    #region Properties

    public static ScoreManager Instance { get; private set; }

    public IReadOnlyDictionary<int, int> PlayerScores => playerScores;

    #endregion

    #region Events

    //Raised on every client when a score is added or updated
    public static event Action OnScoreChanged;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        Instance = this;
        view = GetComponent<PhotonView>();
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        //Ask the players that are already in the game for their scores, in case we joined late
        view.RPC(nameof(RequestScoresRPC), RpcTarget.Others);
    }

    #endregion

    #region Public API

    /// <summary>
    /// Sends a player's score to all the players in the room.
    /// </summary>
    public void UpdatePlayerScore(int actorNumber, int score)
    {
        view.RPC(nameof(UpdateScoreRPC), RpcTarget.All, actorNumber, score);
    }

    /// <summary>
    /// Returns the score of a player, or 0 if there is no such player.
    /// </summary>
    public int GetPlayerScore(int actorNumber)
    {
        return playerScores.TryGetValue(actorNumber, out int score) ? score : 0;
    }

    #endregion

    #region Private Methods

    [PunRPC]
    private void UpdateScoreRPC(int actorNumber, int score)
    {
        playerScores[actorNumber] = score;
        OnScoreChanged?.Invoke();
    }

    //Each player answers with their own score to the player that asked
    [PunRPC]
    private void RequestScoresRPC(PhotonMessageInfo info)
    {
        int myNumber = PhotonNetwork.LocalPlayer.ActorNumber;

        if (playerScores.TryGetValue(myNumber, out int myScore))
        {
            view.RPC(nameof(UpdateScoreRPC), info.Sender, myNumber, myScore);
        }
    }

    #endregion
}
