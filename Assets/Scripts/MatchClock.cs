using ExitGames.Client.Photon;
using Photon.Pun;
using UnityEngine;

/// <summary>
/// Clock of the match, shared by all the players of an online room.
/// The start time is saved in the room, so late players get the right time.
/// </summary>
public class MatchClock : MonoBehaviour
{
    #region Private Fields

    private const string StartTimeKey = "MatchStart";

    private float localStartTime;
    private int serverStartMilliseconds;
    private bool hasServerStart;

    #endregion

    #region Properties

    public float ElapsedSeconds
    {
        get
        {
            if (!hasServerStart) return Time.time - localStartTime;

            return Mathf.Max(0f, (PhotonNetwork.ServerTimestamp - serverStartMilliseconds) / 1000f);
        }
    }

    #endregion

    #region Unity Lifecycle

    private void Update()
    {
        if (!hasServerStart) ReadServerStart();
    }

    #endregion

    #region Public API

    /// <summary>
    /// Starts the clock, or continues with the time of a match that is already running.
    /// </summary>
    public void StartClock()
    {
        localStartTime = Time.time;
        ReadServerStart();

        //The solo mode only needs the local time
        if (hasServerStart || PhotonNetwork.OfflineMode || !PhotonNetwork.IsMasterClient) return;

        Hashtable properties = new Hashtable { { StartTimeKey, PhotonNetwork.ServerTimestamp } };
        PhotonNetwork.CurrentRoom.SetCustomProperties(properties);
    }

    #endregion

    #region Private Methods

    private void ReadServerStart()
    {
        if (PhotonNetwork.OfflineMode || !PhotonNetwork.InRoom) return;
        if (!PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(StartTimeKey, out object startTime)) return;

        serverStartMilliseconds = (int)startTime;
        hasServerStart = true;
    }

    #endregion
}
