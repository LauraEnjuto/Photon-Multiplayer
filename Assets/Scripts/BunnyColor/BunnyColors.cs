using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

/// <summary>
/// Colors the players can choose for their bunny.
/// The choice is a Photon player property, so everyone in the room knows it.
/// </summary>
public static class BunnyColors
{
    #region Private Fields

    private const string ColorKey = "BunnyColor";
    private const int NoColor = -1;

    private static readonly Color[] Palette =
    {
        new Color32(38, 245, 245, 255),  //Cyan
        new Color32(80, 235, 70, 255),   //Green
        new Color32(255, 225, 40, 255),  //Yellow
        new Color32(255, 135, 25, 255),  //Orange
        new Color32(255, 50, 60, 255),   //Red
        new Color32(255, 95, 185, 255),  //Pink
        new Color32(150, 85, 255, 255),  //Purple
        new Color32(255, 255, 255, 255)  //White
    };

    #endregion

    #region Public API

    /// <summary>
    /// Returns a color of the palette, or the first one if the index isn't valid.
    /// </summary>
    public static Color GetColor(int colorIndex)
    {
        bool isValid = colorIndex >= 0 && colorIndex < Palette.Length;

        return isValid ? Palette[colorIndex] : Palette[0];
    }

    /// <summary>
    /// Returns the color index of a player, or -1 if they haven't chosen yet.
    /// </summary>
    public static int GetIndex(Player player)
    {
        return player.CustomProperties.TryGetValue(ColorKey, out object colorIndex) ? (int)colorIndex : NoColor;
    }

    /// <summary>
    /// Shares the color of the local player with everyone in the room.
    /// </summary>
    public static void SetLocalIndex(int colorIndex)
    {
        PhotonNetwork.LocalPlayer.SetCustomProperties(new Hashtable { { ColorKey, colorIndex } });
    }

    /// <summary>
    /// Tells if another player in the room already has this color.
    /// </summary>
    public static bool IsTaken(int colorIndex)
    {
        foreach (Player player in PhotonNetwork.PlayerListOthers)
        {
            if (GetIndex(player) == colorIndex) return true;
        }

        return false;
    }

    /// <summary>
    /// Returns the wanted color if nobody has it, or the first free one.
    /// </summary>
    public static int GetFreeIndex(int wantedIndex)
    {
        if (!IsTaken(wantedIndex)) return wantedIndex;

        for (int i = 0; i < Palette.Length; i++)
        {
            if (!IsTaken(i)) return i;
        }

        return wantedIndex;
    }

    #endregion
}
