using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Switches a button between its on and off sprites.
/// </summary>
public class ChangeButton : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("The two sprites of the button: on and off.")]
    [SerializeField] private Sprite[] buttonSprites;

    [Tooltip("Image that shows the sprite.")]
    [SerializeField] private Image targetButton;

    #endregion

    #region Public API

    /// <summary>
    /// Shows the other sprite. Called by the button's OnClick event.
    /// </summary>
    public void SpriteChange()
    {
        bool isFirstSprite = targetButton.sprite == buttonSprites[0];
        targetButton.sprite = isFirstSprite ? buttonSprites[1] : buttonSprites[0];
    }

    #endregion
}
