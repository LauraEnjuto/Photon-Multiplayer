using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Makes a text grow and shrink in a loop to catch the player's eye.
/// </summary>
public class ScaleTextAnimation : MonoBehaviour
{
    #region Inspector

    [Header("Animation")]
    [Tooltip("Text to animate.")]
    [SerializeField] private TMP_Text text;

    [Tooltip("Largest scale of the text.")]
    [SerializeField, Min(0f)] private float scaleFactor = 1.1f;

    [Tooltip("Time to grow or shrink, in seconds.")]
    [FormerlySerializedAs("duration")]
    [SerializeField, Min(0.01f)] private float durationSeconds = 0.4f;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        text.transform.DOScale(scaleFactor, durationSeconds)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.Linear)
            .SetLink(text.gameObject);
    }

    #endregion
}
