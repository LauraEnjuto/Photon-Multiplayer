using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Creates the local player in a random position of the spawn area.
/// </summary>
public class SpawnPlayer : MonoBehaviour
{
    #region Inspector

    [Header("Prefabs")]
    [Tooltip("Bunny of every player. Each one paints it with their own color.")]
    [FormerlySerializedAs("playerPrefabPlayer1")]
    [SerializeField] private GameObject playerPrefab;

    [Header("Spawn Area")]
    [Tooltip("First limit on the X axis, in meters.")]
    [SerializeField] private float minX;

    [Tooltip("Second limit on the X axis, in meters.")]
    [SerializeField] private float maxX;

    [Tooltip("First limit on the Z axis, in meters.")]
    [SerializeField] private float minY;

    [Tooltip("Second limit on the Z axis, in meters.")]
    [SerializeField] private float maxY;

    #endregion

    #region Private Fields

    private const float SpawnHeight = 0.6f;

    #endregion

    #region Public API

    /// <summary>
    /// Creates the local player for everyone in the room.
    /// </summary>
    public void SpawnPlayerStart()
    {
        PhotonNetwork.Instantiate(playerPrefab.name, GetRandomPosition(), Quaternion.identity);
    }

    /// <summary>
    /// Returns a random position inside the spawn area.
    /// </summary>
    public Vector3 GetRandomPosition()
    {
        return new Vector3(Random.Range(minX, maxX), SpawnHeight, Random.Range(minY, maxY));
    }

    #endregion
}
