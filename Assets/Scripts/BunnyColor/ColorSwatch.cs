using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Round button that shows one color of the bunny color picker.
/// </summary>
public class ColorSwatch : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Button the player clicks.")]
    [SerializeField] private Button button;

    [Tooltip("Circle painted with the color.")]
    [SerializeField] private Image circle;

    [Tooltip("Ring around the chosen color.")]
    [SerializeField] private GameObject selectedRing;

    [Tooltip("Cross over the colors of the other players.")]
    [SerializeField] private GameObject takenMark;

    #endregion

    #region Private Fields

    private const float TakenAlpha = 0.3f;

    #endregion

    #region Properties

    public Button Button => button;

    #endregion

    #region Public API

    /// <summary>
    /// Paints the swatch as free, chosen or taken by another player.
    /// </summary>
    public void Show(Color color, bool isSelected, bool isTaken)
    {
        color.a = isTaken ? TakenAlpha : 1f;
        circle.color = color;

        button.interactable = !isTaken;
        selectedRing.SetActive(isSelected);
        takenMark.SetActive(isTaken);
    }

    #endregion
}
