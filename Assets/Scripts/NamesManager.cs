using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

/// <summary>
/// Keeps the name of every player, by actor number, until the final screen.
/// </summary>
public class NamesManager : MonoBehaviour
{
    #region Private Fields

    private readonly Dictionary<int, string> playerNames = new Dictionary<int, string>();
    private PhotonView view;

    #endregion

    #region Properties

    public static NamesManager Instance { get; private set; }

    public IReadOnlyDictionary<int, string> PlayerNames => playerNames;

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
        //Ask the players that are already in the game for their names, in case we joined late
        view.RPC(nameof(RequestNamesRPC), RpcTarget.Others);
    }

    #endregion

    #region Public API

    /// <summary>
    /// Sends a player's name to all the players in the room.
    /// </summary>
    public void UpdatePlayerName(int actorNumber, string playerName)
    {
        view.RPC(nameof(UpdateNameRPC), RpcTarget.All, actorNumber, playerName);
    }

    /// <summary>
    /// Returns the name of a player, or "null" if there is no such player.
    /// </summary>
    public string GetPlayerName(int actorNumber)
    {
        return playerNames.TryGetValue(actorNumber, out string playerName) ? playerName : "null";
    }

    #endregion

    #region Private Methods

    [PunRPC]
    private void UpdateNameRPC(int actorNumber, string playerName)
    {
        playerNames[actorNumber] = playerName;
    }

    //Each player answers with their own name to the player that asked
    [PunRPC]
    private void RequestNamesRPC(PhotonMessageInfo info)
    {
        int myNumber = PhotonNetwork.LocalPlayer.ActorNumber;

        if (playerNames.TryGetValue(myNumber, out string myName))
        {
            view.RPC(nameof(UpdateNameRPC), info.Sender, myNumber, myName);
        }
    }

    #endregion
}
