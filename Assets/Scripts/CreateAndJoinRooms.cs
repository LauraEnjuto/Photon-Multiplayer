using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;

/// <summary>
/// Lobby screen: creates or joins an online room by its name.
/// </summary>
public class CreateAndJoinRooms : MonoBehaviourPunCallbacks
{
    #region Inspector

    [Header("References")]
    [Tooltip("Name of the room to create.")]
    [SerializeField] private TMP_InputField createInput;

    [Tooltip("Name of the room to join.")]
    [SerializeField] private TMP_InputField joinInput;

    [Tooltip("Tells the player why a room can't be created or joined.")]
    [SerializeField] private TMP_Text messageText;

    #endregion

    #region Public API

    /// <summary>
    /// Creates a room for up to 4 players. Called by the Create button.
    /// </summary>
    public void CreateRoom()
    {
        SoundManager.Instance.PlaySFX("Button");

        //Without a name, the friends couldn't find the room
        if (string.IsNullOrWhiteSpace(createInput.text))
        {
            messageText.text = "Write a room name";
            return;
        }

        RoomOptions roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = 4;

        messageText.text = "";
        PhotonNetwork.CreateRoom(createInput.text, roomOptions);
    }

    /// <summary>
    /// Joins an existing room. Called by the Join button.
    /// </summary>
    public void JoinRoom()
    {
        SoundManager.Instance.PlaySFX("Button");

        if (string.IsNullOrWhiteSpace(joinInput.text))
        {
            messageText.text = "Write a room name";
            return;
        }

        messageText.text = "";
        PhotonNetwork.JoinRoom(joinInput.text);
    }

    /// <summary>
    /// Photon callback: goes to the waiting room.
    /// </summary>
    public override void OnJoinedRoom()
    {
        //The solo mode loads the waiting room by itself
        if (PhotonNetwork.OfflineMode) return;

        PhotonNetwork.LoadLevel("WaitingRoom");
    }

    /// <summary>
    /// Photon callback: explains why the room can't be joined.
    /// </summary>
    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        messageText.text = returnCode switch
        {
            ErrorCode.GameDoesNotExist => "Room not found",
            ErrorCode.GameFull => "The room is full",
            _ => "Can't join the room"
        };
    }

    /// <summary>
    /// Photon callback: explains why the room can't be created.
    /// </summary>
    public override void OnCreateRoomFailed(short returnCode, string message)
    {
        messageText.text = returnCode == ErrorCode.GameIdAlreadyExists
            ? "That room already exists"
            : "Can't create the room";
    }

    #endregion
}
