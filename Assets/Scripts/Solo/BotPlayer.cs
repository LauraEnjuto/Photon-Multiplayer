using Photon.Pun;
using UnityEngine;

/// <summary>
/// Simple bot for the solo mode: walks to the nearest coin and collects it.
/// </summary>
public class BotPlayer : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Animator of the character model.")]
    [SerializeField] private Animator animator;

    [Tooltip("Controller that moves the bot.")]
    [SerializeField] private CharacterController characterController;

    [Header("Movement")]
    [Tooltip("Slowest possible speed, in meters per second.")]
    [SerializeField, Min(0f)] private float minSpeed = 4f;

    [Tooltip("Fastest possible speed, in meters per second.")]
    [SerializeField, Min(0f)] private float maxSpeed = 5.5f;

    [Tooltip("How fast the bot turns towards its target.")]
    [SerializeField, Min(0f)] private float turnSpeed = 10f;

    [Header("Difficulty")]
    [Tooltip("Shortest pause after collecting a coin, in seconds.")]
    [SerializeField, Min(0f)] private float minPauseSeconds = 0.4f;

    [Tooltip("Longest pause after collecting a coin, in seconds.")]
    [SerializeField, Min(0f)] private float maxPauseSeconds = 1.2f;

    #endregion

    #region Private Fields

    private int actorNumber;
    private int score;
    private float speed;
    private float pauseSecondsLeft;
    private Collider targetCoin;

    #endregion

    #region Unity Lifecycle

    private void Update()
    {
        if (!GameController.Instance.IsPlaying)
        {
            animator.SetBool("IsMoving", false);
            return;
        }

        pauseSecondsLeft -= Time.deltaTime;

        if (targetCoin == null && pauseSecondsLeft <= 0f)
        {
            targetCoin = FindNearestCoin();
        }

        animator.SetBool("IsMoving", targetCoin != null);

        if (targetCoin != null)
        {
            MoveToTarget();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            Collect(other, 1);
        }
        else if (other.CompareTag("BigCoin"))
        {
            Collect(other, 5);
        }
    }

    #endregion

    #region Public API

    /// <summary>
    /// Registers the bot in the scoreboard with the number of an empty player slot.
    /// </summary>
    public void Setup(int newActorNumber, string botName)
    {
        actorNumber = newActorNumber;
        speed = Random.Range(minSpeed, maxSpeed);

        NamesManager.Instance.UpdatePlayerName(actorNumber, botName);
        ScoreManager.Instance.UpdatePlayerScore(actorNumber, score);
    }

    #endregion

    #region Private Methods

    private void MoveToTarget()
    {
        //Aim at the center of the collider, because the pivot of the coin is not centered
        Vector3 direction = targetCoin.bounds.center - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        characterController.Move(direction.normalized * speed * Time.deltaTime);
    }

    private void Collect(Collider coin, int points)
    {
        score += points;
        ScoreManager.Instance.UpdatePlayerScore(actorNumber, score);
        CoinEffects.Instance.Play(coin.bounds.center, points);
        PhotonNetwork.Destroy(coin.gameObject);

        //Wait a moment before looking for the next coin, so the bots can be beaten
        targetCoin = null;
        pauseSecondsLeft = Random.Range(minPauseSeconds, maxPauseSeconds);
    }

    private Collider FindNearestCoin()
    {
        GameObject nearestCoin = GetNearest(GameObject.FindGameObjectsWithTag("Coin"), null);
        nearestCoin = GetNearest(GameObject.FindGameObjectsWithTag("BigCoin"), nearestCoin);

        return nearestCoin == null ? null : nearestCoin.GetComponent<Collider>();
    }

    private GameObject GetNearest(GameObject[] coins, GameObject nearestCoin)
    {
        foreach (GameObject coin in coins)
        {
            if (nearestCoin == null || SqrDistanceTo(coin) < SqrDistanceTo(nearestCoin))
            {
                nearestCoin = coin;
            }
        }

        return nearestCoin;
    }

    private float SqrDistanceTo(GameObject other)
    {
        return (other.transform.position - transform.position).sqrMagnitude;
    }

    #endregion
}
