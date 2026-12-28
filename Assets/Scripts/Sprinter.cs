using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Lets the local player sprint with left shift while there is stamina.
/// </summary>
public class Sprinter : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Movement script whose speed changes when sprinting.")]
    [FormerlySerializedAs("playerMov")]
    [SerializeField] private MovementStateManager playerMovement;

    [Tooltip("Animator of the character model.")]
    [FormerlySerializedAs("anim")]
    [SerializeField] private Animator animator;

    #endregion

    #region Private Fields

    //A full stamina bar lasts one second and needs four seconds to refill
    private const float MaxStamina = 1f;
    private const float RefillPerSecond = 0.25f;
    private const float SprintSpeedMultiplier = 4f;
    private const float WalkAnimationSpeed = 1f;
    private const float SprintAnimationSpeed = 3f;

    private float stamina = MaxStamina;
    private float walkSpeed;
    private bool isSprinting;
    private Slider staminaBar;
    private PhotonView view;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        view = GetComponent<PhotonView>();

        //The player is created at runtime, so the scene bar can't be set in the inspector
        staminaBar = GameObject.FindGameObjectWithTag("Sprinter").GetComponent<Slider>();
    }

    private void Start()
    {
        walkSpeed = playerMovement.MoveSpeed;
    }

    private void Update()
    {
        if (!view.IsMine) return;

        if (!GameController.Instance.IsPlaying)
        {
            staminaBar.gameObject.SetActive(false);
            return;
        }

        ReadInput();
        UpdateStamina();
        staminaBar.value = stamina;
    }

    #endregion

    #region Private Methods

    private void ReadInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && playerMovement.IsMoving)
        {
            SetSprinting(true);
        }

        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            SetSprinting(false);
        }
    }

    private void UpdateStamina()
    {
        if (!isSprinting)
        {
            stamina = Mathf.Min(MaxStamina, stamina + RefillPerSecond * Time.deltaTime);
            return;
        }

        stamina = Mathf.Max(0f, stamina - Time.deltaTime);

        if (stamina <= 0f) SetSprinting(false);
    }

    private void SetSprinting(bool shouldSprint)
    {
        isSprinting = shouldSprint;
        playerMovement.MoveSpeed = shouldSprint ? walkSpeed * SprintSpeedMultiplier : walkSpeed;
        animator.SetFloat("Speed", shouldSprint ? SprintAnimationSpeed : WalkAnimationSpeed);
    }

    #endregion
}
