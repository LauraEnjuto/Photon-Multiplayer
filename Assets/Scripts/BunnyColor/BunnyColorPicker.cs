using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;
using Hashtable = ExitGames.Client.Photon.Hashtable;

/// <summary>
/// Waiting room panel where each player chooses the color of their bunny.
/// Two players can't have the same color.
/// </summary>
public class BunnyColorPicker : MonoBehaviourPunCallbacks
{
    #region Inspector

    [Header("References")]
    [Tooltip("One swatch for each color, in the order of the palette.")]
    [SerializeField] private ColorSwatch[] swatches;

    [Tooltip("Stripes of the bunny drawing, tinted with the chosen color.")]
    [SerializeField] private Image bunnyStripes;

    #endregion

    #region Private Fields

    private const string SavedColorKey = "BunnyColor";

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        if (!PhotonNetwork.InRoom) return;

        for (int i = 0; i < swatches.Length; i++)
        {
            int colorIndex = i;
            swatches[i].Button.onClick.AddListener(() => ChooseColor(colorIndex));
        }

        int savedIndex = PlayerPrefs.GetInt(SavedColorKey, 0);
        BunnyColors.SetLocalIndex(BunnyColors.GetFreeIndex(savedIndex));
        Refresh();
    }

    #endregion

    #region Public API

    /// <summary>
    /// Photon callback: a player chose a color.
    /// </summary>
    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        LeaveRepeatedColor();
        Refresh();
    }

    /// <summary>
    /// Photon callback: the color of the player that left is free again.
    /// </summary>
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Refresh();
    }

    #endregion

    #region Private Methods

    private void ChooseColor(int colorIndex)
    {
        if (BunnyColors.IsTaken(colorIndex)) return;

        SoundManager.Instance.PlaySFX("Button");
        PlayerPrefs.SetInt(SavedColorKey, colorIndex);
        BunnyColors.SetLocalIndex(colorIndex);
    }

    //If two players choose the same color at once, the one that joined first keeps it
    private void LeaveRepeatedColor()
    {
        int myIndex = BunnyColors.GetIndex(PhotonNetwork.LocalPlayer);

        foreach (Player player in PhotonNetwork.PlayerListOthers)
        {
            bool joinedBefore = player.ActorNumber < PhotonNetwork.LocalPlayer.ActorNumber;
            if (!joinedBefore || BunnyColors.GetIndex(player) != myIndex) continue;

            BunnyColors.SetLocalIndex(BunnyColors.GetFreeIndex(myIndex));
            return;
        }
    }

    private void Refresh()
    {
        int myIndex = BunnyColors.GetIndex(PhotonNetwork.LocalPlayer);
        bunnyStripes.color = BunnyColors.GetColor(myIndex);

        for (int i = 0; i < swatches.Length; i++)
        {
            swatches[i].Show(BunnyColors.GetColor(i), i == myIndex, BunnyColors.IsTaken(i));
        }
    }

    #endregion
}
