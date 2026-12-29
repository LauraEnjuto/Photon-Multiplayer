using System.Collections;
using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

/// <summary>
/// Runs the match: timer, rounds, coins and the final result.
/// </summary>
public class GameController : MonoBehaviour
{
    #region Inspector

    [Header("Spawn Settings")]
    [Tooltip("Coin worth 1 point.")]
    [SerializeField] private GameObject smallCoinPrefab;

    [Tooltip("Coin worth 5 points.")]
    [SerializeField] private GameObject bigCoinPrefab;

    [Tooltip("Chance of a coin in each checked position, in percent.")]
    [FormerlySerializedAs("spawnChance")]
    [SerializeField, Range(0f, 100f)] private float spawnChancePercent = 4f;

    [Tooltip("Creates the local player.")]
    [SerializeField] private SpawnPlayer spawnPlayer;

    [Tooltip("Creates the bots in the solo mode.")]
    [SerializeField] private BotSpawner botSpawner;

    [Tooltip("Time of the match, the same for all the players.")]
    [SerializeField] private MatchClock matchClock;

    [Header("Raycast Settings")]
    [Tooltip("Distance between two checked positions, in meters.")]
    [SerializeField, Min(0.1f)] private float distanceBetweenChecks = 3f;

    [Tooltip("Height where the rays start, in meters.")]
    [SerializeField] private float heightOfCheck = 10f;

    [Tooltip("Length of the rays, in meters.")]
    [SerializeField] private float rangeOfCheck = 30f;

    [Tooltip("Layers where a coin can appear.")]
    [SerializeField] private LayerMask layerMask;

    [Tooltip("Largest X and Z of the spawn area (Y is the Z axis).")]
    [SerializeField] private Vector2 positivePosition;

    [Tooltip("Smallest X and Z of the spawn area (Y is the Z axis).")]
    [SerializeField] private Vector2 negativePosition;

    [Header("Round Settings")]
    [Tooltip("Duration of each round, in seconds.")]
    [FormerlySerializedAs("singleRoundDuration")]
    [SerializeField, Min(1)] private int roundDurationSeconds = 30;

    [Tooltip("Number of rounds in a match.")]
    [SerializeField, Min(1)] private int numberOfRounds = 6;

    [Header("UI")]
    [Tooltip("Text with the remaining time.")]
    [SerializeField] private TMP_Text timerTMP;

    [Tooltip("Text with the current round.")]
    [SerializeField] private TMP_Text roundTMP;

    [Tooltip("Text with the winner of the match.")]
    [SerializeField] private TMP_Text gameResultTMP;

    [Tooltip("Announces each new round.")]
    [SerializeField] private RoundAnnouncer roundAnnouncer;

    #endregion

    #region Private Fields

    private const int MaxPlayers = 4;
    private const float GameOverDelaySeconds = 5f;
    private const float CoinChangeDelaySeconds = 0.5f;

    private int currentRound = 1;

    #endregion

    #region Properties

    public static GameController Instance { get; private set; }

    public bool IsPlaying { get; private set; }

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SoundManager.Instance.SfxSource2.pitch = 1f;
    }

    private void Update()
    {
        if (!IsPlaying) return;

        UpdateTimer();
    }

    #endregion

    #region Public API

    /// <summary>
    /// Starts the match. Called when the countdown ends.
    /// </summary>
    public void BeginGame()
    {
        IsPlaying = true;
        SoundManager.Instance.PlayMusic("Theme");
        matchClock.StartClock();

        spawnPlayer.SpawnPlayerStart();

        if (PhotonNetwork.OfflineMode)
        {
            botSpawner.SpawnBots();
        }

        //A player that joins late finds the coins already created
        currentRound = GetRoundFromClock();
        if (currentRound == 1) SpawnCoins();
    }

    #endregion

    #region Private Methods

    private void EndGame()
    {
        IsPlaying = false;
        StopAllCoroutines();
        DestroyCoins();
        roundAnnouncer.Hide();

        timerTMP.color = Color.red;
        SoundManager.Instance.MusicSource.Stop();
        SoundManager.Instance.SfxSource2.pitch = 1f;
        SoundManager.Instance.PlaySFX("GameEnd");

        ShowGameResult();
        Invoke(nameof(LoadGameOverScene), GameOverDelaySeconds);
    }

    private void LoadGameOverScene()
    {
        //The room must not stay open with a finished match
        if (!PhotonNetwork.OfflineMode && PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }

        SceneManager.LoadScene("GameOverScene");
    }

    private void UpdateTimer()
    {
        float matchDurationSeconds = roundDurationSeconds * numberOfRounds;
        float secondsLeft = Mathf.Max(0f, matchDurationSeconds - matchClock.ElapsedSeconds);

        int minutes = Mathf.FloorToInt(secondsLeft / 60);
        int seconds = Mathf.FloorToInt(secondsLeft % 60);

        roundTMP.text = $"Round {currentRound}";
        timerTMP.text = $"{minutes:00}:{seconds:00}";

        if (secondsLeft <= 0f)
        {
            EndGame();
            return;
        }

        int round = GetRoundFromClock();
        if (round != currentRound) StartRound(round);
    }

    private int GetRoundFromClock()
    {
        int round = Mathf.FloorToInt(matchClock.ElapsedSeconds / roundDurationSeconds) + 1;
        return Mathf.Clamp(round, 1, numberOfRounds);
    }

    private void StartRound(int round)
    {
        currentRound = round;
        roundAnnouncer.Announce(round, round == numberOfRounds);

        if (round == numberOfRounds / 2)
        {
            SoundManager.Instance.PlaySFX2("HavingFun");
        }

        StartCoroutine(ReplaceCoins());
    }

    private IEnumerator ReplaceCoins()
    {
        DestroyCoins();

        yield return new WaitForSeconds(CoinChangeDelaySeconds);

        SpawnCoins();
    }

    //Check a grid of positions and try to place a coin where there is floor
    private void SpawnCoins()
    {
        //Room objects are only created by the master client, so there are no duplicates
        if (!PhotonNetwork.IsMasterClient) return;

        for (float x = negativePosition.x; x < positivePosition.x; x += distanceBetweenChecks)
        {
            for (float z = negativePosition.y; z < positivePosition.y; z += distanceBetweenChecks)
            {
                Vector3 rayOrigin = new Vector3(x, heightOfCheck, z);

                if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, rangeOfCheck, layerMask)) continue;
                if (spawnChancePercent <= Random.Range(0, 101)) continue;

                SpawnCoin(hit.point);
            }
        }
    }

    private void SpawnCoin(Vector3 floorPoint)
    {
        //One of every six coins is big
        GameObject coinPrefab = Random.Range(0, 6) < 5 ? smallCoinPrefab : bigCoinPrefab;
        Vector3 position = new Vector3(floorPoint.x, 0.1f, floorPoint.z);
        Quaternion rotation = Quaternion.Euler(0f, Random.Range(0, 360), 0f);

        PhotonNetwork.InstantiateRoomObject(coinPrefab.name, position, rotation);
    }

    private void DestroyCoins()
    {
        //The master client destroys the coins for all the players
        if (!PhotonNetwork.IsMasterClient) return;

        DestroyAllWithTag("Coin");
        DestroyAllWithTag("BigCoin");
    }

    private void DestroyAllWithTag(string coinTag)
    {
        foreach (GameObject coin in GameObject.FindGameObjectsWithTag(coinTag))
        {
            PhotonNetwork.Destroy(coin);
        }
    }

    private void ShowGameResult()
    {
        int winnerNumber = 1;
        bool isTie = false;

        for (int actorNumber = 2; actorNumber <= MaxPlayers; actorNumber++)
        {
            int score = ScoreManager.Instance.GetPlayerScore(actorNumber);
            int bestScore = ScoreManager.Instance.GetPlayerScore(winnerNumber);

            if (score == bestScore) isTie = true;
            if (score <= bestScore) continue;

            winnerNumber = actorNumber;
            isTie = false;
        }

        gameResultTMP.gameObject.SetActive(true);
        gameResultTMP.text = isTie
            ? "It's a tie!"
            : $"{NamesManager.Instance.GetPlayerName(winnerNumber)} wins!";
    }

    #endregion
}
