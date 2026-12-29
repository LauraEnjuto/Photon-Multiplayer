using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Shows a big animated text when a new round starts.
/// </summary>
public class RoundAnnouncer : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Text in the center of the screen.")]
    [SerializeField] private TMP_Text roundText;

    [Header("Animation")]
    [Tooltip("Time that the text stays on screen, in seconds.")]
    [SerializeField, Min(0f)] private float visibleSeconds = 0.8f;

    [Tooltip("Time to appear or disappear, in seconds.")]
    [SerializeField, Min(0.01f)] private float transitionSeconds = 0.3f;

    #endregion

    #region Public API

    /// <summary>
    /// Announces a round. The last one has its own message.
    /// </summary>
    public void Announce(int round, bool isLastRound)
    {
        roundText.text = isLastRound ? "Last round!" : $"Round {round}";
        roundText.gameObject.SetActive(true);

        Transform textTransform = roundText.transform;
        textTransform.localScale = Vector3.zero;

        DOTween.Sequence()
            .Append(textTransform.DOScale(1f, transitionSeconds).SetEase(Ease.OutBack))
            .AppendInterval(visibleSeconds)
            .Append(textTransform.DOScale(0f, transitionSeconds).SetEase(Ease.InBack))
            .OnComplete(Hide)
            .SetLink(roundText.gameObject);
    }

    /// <summary>
    /// Hides the text at once, so it never covers the result of the match.
    /// </summary>
    public void Hide()
    {
        roundText.gameObject.SetActive(false);
    }

    #endregion
}
