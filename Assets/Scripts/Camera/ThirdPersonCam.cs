using UnityEngine;

/// <summary>
/// Turns the player model towards the movement direction, seen from the camera.
/// </summary>
public class ThirdPersonCam : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Transform that stores the view direction.")]
    [SerializeField] private Transform orientation;

    [Tooltip("Root of the player.")]
    [SerializeField] private Transform player;

    [Tooltip("Model that turns.")]
    [SerializeField] private Transform playerObj;

    [Header("Movement")]
    [Tooltip("How fast the model turns.")]
    [SerializeField, Min(0f)] private float rotationSpeed;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Vector3 cameraPosition = new Vector3(transform.position.x, player.position.y, transform.position.z);
        orientation.forward = (player.position - cameraPosition).normalized;

        Vector3 inputDirection = orientation.forward * Input.GetAxis("Vertical") + orientation.right * Input.GetAxis("Horizontal");
        if (inputDirection == Vector3.zero) return;

        playerObj.forward = Vector3.Slerp(playerObj.forward, inputDirection.normalized, Time.deltaTime * rotationSpeed);
    }

    #endregion
}
