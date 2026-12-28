using UnityEngine;

/// <summary>
/// Creates the bots of the solo mode in the same area as the players.
/// </summary>
public class BotSpawner : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Bot prefab. It is local, so it needs no PhotonView.")]
    [SerializeField] private BotPlayer botPrefab;

    [Tooltip("Player spawner that defines the spawn area.")]
    [SerializeField] private SpawnPlayer playerSpawner;

    [Header("Bot Settings")]
    [Tooltip("Names shown in the scoreboard, one per bot.")]
    [SerializeField] private string[] botNames = { "Spinny", "Twirly", "Whirly" };

    #endregion

    #region Public API

    /// <summary>
    /// Creates the bots and gives them the actor numbers after the player's.
    /// </summary>
    public void SpawnBots()
    {
        for (int i = 0; i < SoloMode.BotCount; i++)
        {
            BotPlayer bot = Instantiate(botPrefab, playerSpawner.GetRandomPosition(), Quaternion.identity);

            //The human player is always number 1 in an offline room
            bot.Setup(i + 2, botNames[i]);
        }
    }

    #endregion
}
