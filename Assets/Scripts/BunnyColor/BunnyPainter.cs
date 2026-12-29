using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Hashtable = ExitGames.Client.Photon.Hashtable;

/// <summary>
/// Paints the stripes of a bunny with the color its player chose.
/// </summary>
public class BunnyPainter : MonoBehaviourPunCallbacks
{
    #region Inspector

    [Header("References")]
    [Tooltip("Renderer of the bunny. The stripes are its first material.")]
    [SerializeField] private Renderer bunnyRenderer;

    #endregion

    #region Private Fields

    private const int StripesMaterialIndex = 0;
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        Paint();
    }

    #endregion

    #region Public API

    /// <summary>
    /// Photon callback: the color can arrive after the bunny.
    /// </summary>
    public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        if (targetPlayer.Equals(photonView.Owner)) Paint();
    }

    #endregion

    #region Private Methods

    private void Paint()
    {
        Color color = BunnyColors.GetColor(BunnyColors.GetIndex(photonView.Owner));

        //A property block changes only this bunny, not the shared material
        MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
        propertyBlock.SetColor(EmissionColorId, color);
        bunnyRenderer.SetPropertyBlock(propertyBlock, StripesMaterialIndex);
    }

    #endregion
}
