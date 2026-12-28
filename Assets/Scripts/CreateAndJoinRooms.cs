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

    #endregion

    #region Public API

    /// <summary>
    /// Creates a room for up to 4 players. Called by the Create button.
    /// </summary>
    public void CreateRoom()
    {
        RoomOptions roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = 4;

        SoundManager.Instance.PlaySFX("Button");
        PhotonNetwork.CreateRoom(createInput.text, roomOptions);
    }

    /// <summary>
    /// Joins an existing room. Called by the Join button.
    /// </summary>
    public void JoinRoom()
    {
        SoundManager.Instance.PlaySFX("Button");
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

    #endregion
}
