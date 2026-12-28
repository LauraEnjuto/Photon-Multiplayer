using Photon.Pun;
using Photon.Realtime;

/// <summary>
/// Single player mode: an offline Photon room where bots use the actor numbers 2 to 4.
/// </summary>
public static class SoloMode
{
    #region Properties

    public const int BotCount = 3;

    //True when the player chose the solo mode and still has to choose a name
    public static bool IsSelected { get; set; }

    #endregion

    #region Public API

    /// <summary>
    /// Opens an offline room and goes to the waiting room.
    /// The client must be disconnected from Photon first.
    /// </summary>
    public static void StartRoom()
    {
        RoomOptions roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = 4;

        PhotonNetwork.OfflineMode = true;
        PhotonNetwork.CreateRoom("Solo", roomOptions);
        PhotonNetwork.LoadLevel("WaitingRoom");
    }

    #endregion
}
