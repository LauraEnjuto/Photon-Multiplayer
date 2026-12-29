using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Waiting room: shows how many players there are and lets the owner start the match.
/// </summary>
public class Matchmaking : MonoBehaviourPunCallbacks
{
    #region Inspector

    [Header("UI Settings")]
    [Tooltip("Starts the match. Only visible for the room owner.")]
    [SerializeField] private Button playButton;

    [Tooltip("Text with the number of players in the room.")]
    [SerializeField] private TMP_Text playerCount;

    [Tooltip("Text with the name of the room, to share it with friends.")]
    [SerializeField] private TMP_Text roomNameText;

    [Tooltip("Message for the players that can't start the match.")]
    [SerializeField] private GameObject waitingMessage;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        if (!PhotonNetwork.InRoom)
        {
            Debug.LogError("Not in a room!");
            return;
        }

        ShowStartButton();
        playButton.onClick.AddListener(StartMatch);

        roomNameText.text = PhotonNetwork.OfflineMode ? "Solo match" : $"Room: {PhotonNetwork.CurrentRoom.Name}";

        SoundManager.Instance.PlaySFX("PlayerJoinRoom");
        UpdatePlayerCount();
    }

    #endregion

    #region Public API

    /// <summary>
    /// Photon callback: another player entered the room.
    /// </summary>
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        SoundManager.Instance.PlaySFX("PlayerJoinRoom");
        UpdatePlayerCount();
    }

    /// <summary>
    /// Photon callback: another player left the room.
    /// </summary>
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdatePlayerCount();
    }

    /// <summary>
    /// Photon callback: the owner left, so another player can start the match.
    /// </summary>
    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        ShowStartButton();
    }

    #endregion

    #region Private Methods

    private void ShowStartButton()
    {
        playButton.gameObject.SetActive(PhotonNetwork.IsMasterClient);
        waitingMessage.SetActive(!PhotonNetwork.IsMasterClient);
    }

    private void StartMatch()
    {
        SoundManager.Instance.PlaySFX("Button");

        //Buffered, so players that join later also go to the game
        photonView.RPC(nameof(ChangeSceneRPC), RpcTarget.AllBuffered, "GameScene");
    }

    private void UpdatePlayerCount()
    {
        //In the solo mode the bots fill the empty places
        int botCount = PhotonNetwork.OfflineMode ? SoloMode.BotCount : 0;

        playerCount.text = $"{PhotonNetwork.CurrentRoom.PlayerCount + botCount} / {PhotonNetwork.CurrentRoom.MaxPlayers}";
    }

    [PunRPC]
    private void ChangeSceneRPC(string sceneName)
    {
        PhotonNetwork.LoadLevel(sceneName);
    }

    #endregion
}
