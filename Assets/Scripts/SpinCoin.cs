using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Makes a coin spin around itself.
/// </summary>
public class SpinCoin : MonoBehaviour
{
    #region Inspector

    [Header("Movement")]
    [Tooltip("Spin speed, in degrees per second.")]
    [FormerlySerializedAs("coinSpeed")]
    [SerializeField] private float spinDegreesPerSecond = 250f;

    #endregion

    #region Unity Lifecycle

    private void Update()
    {
        transform.Rotate(0f, spinDegreesPerSecond * Time.deltaTime, 0f, Space.Self);
    }

    #endregion
}
