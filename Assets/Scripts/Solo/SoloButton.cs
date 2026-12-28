using System.Collections;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Button that starts the single player mode from the title screen or the lobby.
/// </summary>
public class SoloButton : MonoBehaviour
{
    #region Private Fields

    private bool isStarting;

    #endregion

    #region Public API

    /// <summary>
    /// Starts the solo mode. Called by the button's OnClick event.
    /// </summary>
    public void PlaySolo()
    {
        if (isStarting) return;

        isStarting = true;
        SoloMode.IsSelected = true;
        SoundManager.Instance.PlaySFX("Button");

        StartCoroutine(StartSolo());
    }

    #endregion

    #region Private Methods

    private IEnumerator StartSolo()
    {
        //The offline mode can only start when there is no connection to Photon
        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.Disconnect();
            yield return new WaitUntil(() => PhotonNetwork.NetworkClientState == ClientState.Disconnected);
        }

        //In the lobby the player already has a name
        if (ChooseAName.Instance != null)
        {
            SoloMode.StartRoom();
        }
        else
        {
            SceneManager.LoadScene("ChooseAName");
        }
    }

    #endregion
}
