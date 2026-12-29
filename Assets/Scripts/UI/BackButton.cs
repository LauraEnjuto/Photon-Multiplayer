using System.Collections;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Button that goes back to the title screen and closes the connection to Photon.
/// </summary>
[RequireComponent(typeof(Button))]
public class BackButton : MonoBehaviour
{
    #region Private Fields

    private Button button;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(GoBack);
    }

    #endregion

    #region Private Methods

    private void GoBack()
    {
        button.interactable = false;
        SoundManager.Instance.PlaySFX("Button");

        StartCoroutine(ReturnToTitle());
    }

    private IEnumerator ReturnToTitle()
    {
        //Both modes need to start without a connection
        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.Disconnect();
            yield return new WaitUntil(() => PhotonNetwork.NetworkClientState == ClientState.Disconnected);
        }

        if (ChooseAName.Instance != null) Destroy(ChooseAName.Instance.gameObject);

        SceneManager.LoadScene("TitleScreen");
    }

    #endregion
}
