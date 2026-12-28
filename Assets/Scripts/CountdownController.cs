using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Shows the countdown before the game and starts it when it ends.
/// </summary>
public class CountdownController : MonoBehaviour
{
    #region Inspector

    [Header("Countdown Settings")]
    [Tooltip("Text that shows the remaining seconds.")]
    [SerializeField] private TMP_Text countdownTMP;

    [Tooltip("Countdown duration, in seconds.")]
    [FormerlySerializedAs("countdownTime")]
    [SerializeField, Min(0)] private int countdownSeconds = 3;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        SoundManager.Instance.MusicSource.Stop();
        SoundManager.Instance.SfxSource.volume = 0.5f;
        SoundManager.Instance.PlaySFX("Countdown");
        StartCoroutine(CountdownToStart());
    }

    #endregion

    #region Private Methods

    private IEnumerator CountdownToStart()
    {
        for (int secondsLeft = countdownSeconds; secondsLeft > 0; secondsLeft--)
        {
            countdownTMP.text = secondsLeft.ToString();
            SoundManager.Instance.PlaySFX("Countdown");

            yield return new WaitForSeconds(1f);
        }

        SoundManager.Instance.PlaySFX("GameStart");
        countdownTMP.text = "GO!";
        GameController.Instance.BeginGame();
        SoundManager.Instance.SfxSource.volume = 1f;

        yield return new WaitForSeconds(1f);

        countdownTMP.gameObject.SetActive(false);
    }

    #endregion
}
