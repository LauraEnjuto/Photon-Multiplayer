using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Shows sparks and a "+1" or "+5" text where a coin is collected.
/// </summary>
public class CoinEffects : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Particles emitted when a coin is collected.")]
    [SerializeField] private ParticleSystem sparks;

    [Tooltip("Text created above a collected coin.")]
    [SerializeField] private TMP_Text pointsTextPrefab;

    [Tooltip("Camera that the texts look at.")]
    [SerializeField] private Camera playerCamera;

    [Header("Small Coin")]
    [Tooltip("Color of the effects of a small coin.")]
    [SerializeField] private Color smallCoinColor = new Color(1f, 0.8f, 0.25f);

    [Tooltip("Number of sparks of a small coin.")]
    [SerializeField, Min(0)] private int smallCoinSparks = 20;

    [Header("Big Coin")]
    [Tooltip("Color of the effects of a big coin.")]
    [SerializeField] private Color bigCoinColor = new Color(1f, 0.25f, 0.45f);

    [Tooltip("Number of sparks of a big coin.")]
    [SerializeField, Min(0)] private int bigCoinSparks = 55;

    [Tooltip("Size of the text of a big coin compared to a small one.")]
    [SerializeField, Min(0.1f)] private float bigCoinTextScale = 1.5f;

    [Header("Text Animation")]
    [Tooltip("How high the text moves, in meters.")]
    [SerializeField] private float riseDistanceMeters = 1.8f;

    [Tooltip("Time that the text is visible, in seconds.")]
    [SerializeField, Min(0.1f)] private float textDurationSeconds = 0.9f;

    #endregion

    #region Properties

    public static CoinEffects Instance { get; private set; }

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        Instance = this;
    }

    #endregion

    #region Public API

    /// <summary>
    /// Plays the effects of a collected coin in the given position.
    /// </summary>
    public void Play(Vector3 position, int points)
    {
        bool isBigCoin = points > 1;
        Color color = isBigCoin ? bigCoinColor : smallCoinColor;

        EmitSparks(position, color, isBigCoin ? bigCoinSparks : smallCoinSparks);
        ShowPoints(position, color, points, isBigCoin ? bigCoinTextScale : 1f);
    }

    #endregion

    #region Private Methods

    private void EmitSparks(Vector3 position, Color color, int amount)
    {
        //The particles live in world space, so one system is enough for all the coins
        sparks.transform.position = position;

        ParticleSystem.MainModule main = sparks.main;
        main.startColor = color;

        sparks.Emit(amount);
    }

    private void ShowPoints(Vector3 position, Color color, int points, float textScale)
    {
        TMP_Text pointsText = Instantiate(pointsTextPrefab, position + Vector3.up, playerCamera.transform.rotation);
        pointsText.text = $"+{points}";
        pointsText.color = color;

        Transform textTransform = pointsText.transform;
        textTransform.localScale = Vector3.zero;

        float growSeconds = textDurationSeconds * 0.25f;
        float shrinkSeconds = textDurationSeconds * 0.25f;

        DOTween.Sequence()
            .Append(textTransform.DOScale(textScale, growSeconds).SetEase(Ease.OutBack))
            .Insert(0f, textTransform.DOMoveY(textTransform.position.y + riseDistanceMeters, textDurationSeconds))
            .Insert(textDurationSeconds - shrinkSeconds, textTransform.DOScale(0f, shrinkSeconds))
            .OnComplete(() => Destroy(pointsText.gameObject))
            .SetLink(pointsText.gameObject);
    }

    #endregion
}
