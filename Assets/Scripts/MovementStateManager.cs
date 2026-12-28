using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Moves the local player with the keyboard and plays its animation and steps.
/// </summary>
public class MovementStateManager : MonoBehaviour
{
    #region Inspector

    [Header("Movement")]
    [Tooltip("Walking speed, in meters per second.")]
    [SerializeField, Min(0f)] private float moveSpeed = 3f;

    [Header("References")]
    [Tooltip("Animator of the character model.")]
    [FormerlySerializedAs("anim")]
    [SerializeField] private Animator animator;

    [Tooltip("Controller that moves the player.")]
    [FormerlySerializedAs("controller")]
    [SerializeField] private CharacterController characterController;

    [Tooltip("Rigidbody that is frozen when the match ends.")]
    [FormerlySerializedAs("rb")]
    [SerializeField] private Rigidbody playerRigidbody;

    [Tooltip("Camera that follows the player. Only active for the local player.")]
    [FormerlySerializedAs("TPCam")]
    [SerializeField] private GameObject thirdPersonCamera;

    #endregion

    #region Private Fields

    private const float MinStepPitch = 0.5f;
    private const float MaxStepPitch = 1.5f;
    private const float TurnSmoothSeconds = 0.1f;

    private float turnVelocity;
    private Vector3 moveDirection;
    private Transform mainCamera;
    private PhotonView view;

    #endregion

    #region Properties

    public float MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = value;
    }

    public bool IsMoving => moveDirection.magnitude >= 0.1f;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        //The player is created at runtime, so the scene camera can't be set in the inspector
        mainCamera = GameObject.FindGameObjectWithTag("Main Camera").transform;
        view = GetComponent<PhotonView>();
    }

    private void Start()
    {
        if (view.IsMine)
        {
            thirdPersonCamera.SetActive(true);
        }
    }

    private void Update()
    {
        if (!view.IsMine) return;

        if (!GameController.Instance.IsPlaying)
        {
            StopMoving();
            return;
        }

        Move();
        UpdateSteps();
        animator.SetBool("IsMoving", IsMoving);
    }

    #endregion

    #region Private Methods

    private void Move()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;

        //The player always looks where the camera looks
        float angleDegrees = Mathf.SmoothDampAngle(transform.eulerAngles.y, mainCamera.eulerAngles.y, ref turnVelocity, TurnSmoothSeconds);
        transform.rotation = Quaternion.Euler(0f, angleDegrees, 0f);

        //Normalize the direction so the player doesn't go faster when moving diagonally
        characterController.Move(moveDirection.normalized * moveSpeed * Time.deltaTime);
    }

    private void UpdateSteps()
    {
        AudioSource stepsSource = SoundManager.Instance.StepsSource;

        if (!IsMoving)
        {
            stepsSource.Stop();
            return;
        }

        if (!stepsSource.isPlaying)
        {
            SoundManager.Instance.PlaySteps("Footsteps");
        }

        stepsSource.pitch = Random.Range(MinStepPitch, MaxStepPitch);
    }

    private void StopMoving()
    {
        playerRigidbody.constraints = RigidbodyConstraints.FreezePosition;
        animator.SetBool("IsMoving", false);
        SoundManager.Instance.StepsSource.Stop();
    }

    #endregion
}
