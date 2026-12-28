using Photon.Pun;
using UnityEngine.SceneManagement;

/// <summary>
/// Connects to the Photon server and opens the name screen when it is ready.
/// </summary>
public class ConnectToServer : MonoBehaviourPunCallbacks
{
    #region Unity Lifecycle

    private void Start()
    {
        SoloMode.IsSelected = false;
        PhotonNetwork.ConnectUsingSettings();
    }

    #endregion

    #region Public API

    /// <summary>
    /// Photon callback: joins the lobby once connected.
    /// </summary>
    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
    }

    /// <summary>
    /// Photon callback: goes to the name screen once in the lobby.
    /// </summary>
    public override void OnJoinedLobby()
    {
        SceneManager.LoadScene("ChooseAName");
    }

    #endregion
}
