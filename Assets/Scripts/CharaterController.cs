using UnityEngine;
using UnityEngine.InputSystem;

public class CharaterController : MonoBehaviour
{
    public Transform cameraTransform;

    public InputActionAsset inputAction;
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction sprintAction;
    private InputAction crouchAction;

    public float moveSpeed = 5.0f;
    public float lookSpeed = 0.25f;

    public float crouchSpeedMultiplier = 0.5f;

    public float standingHeight = 2.0f;
    public float crouchingHeight = 1.0f;

    public float cameraStandingY = 0.8f;
    public float cameraCrouchingY = 0.4f;

    private bool isCrouching = false;

    private float pitch = 0.0f;
    private float yaw = 0.0f;

    private void Awake()
    {
        moveAction = inputAction.FindAction("Player/Move");
        lookAction = inputAction.FindAction("Player/Look");
        sprintAction = inputAction.FindAction("Player/Sprint");
        crouchAction = inputAction.FindAction("Player/Crouch");
    }

    private void OnEnable()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        inputAction.Enable();
    }

    private void OnDisable()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        inputAction.Disable();
    }

    void Update()
    {
        HandleCrouch();
        MovePlayer();
        LookAround();
    }

    private void HandleCrouch()
    {
        if (crouchAction.WasPressedThisFrame())
        {
            isCrouching = !isCrouching;

            if (isCrouching)
            {
                transform.localScale = new Vector3(1, crouchingHeight / standingHeight, 1);
                cameraTransform.localPosition = new Vector3(0, cameraCrouchingY, 0);
            }
            else
            {
                transform.localScale = new Vector3(1, 1, 1);
                cameraTransform.localPosition = new Vector3(0, cameraStandingY, 0);
            }
        }
    }

    private void MovePlayer()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        Vector3 forward = cameraTransform.forward;
        forward.y = 0.0f;
        forward.Normalize();

        Vector3 right = cameraTransform.right;
        right.y = 0.0f;
        right.Normalize();

        Vector3 movement = forward * moveInput.y + right * moveInput.x;

        float currentSpeed = moveSpeed;

        if (sprintAction.IsPressed() && !isCrouching)
        {
            currentSpeed = moveSpeed * 2.0f;
        }

        if (isCrouching)
        {
            currentSpeed = moveSpeed * crouchSpeedMultiplier;
        }

        transform.position += currentSpeed * movement * Time.deltaTime;
    }

    private void LookAround()
    {
        Vector2 lookInput = lookAction.ReadValue<Vector2>();

        yaw += lookInput.x * lookSpeed;
        pitch -= lookInput.y * lookSpeed;

        pitch = Mathf.Clamp(pitch, -75.0f, 75.0f);

        cameraTransform.localRotation = Quaternion.Euler(pitch, 0.0f, 0.0f);
        transform.rotation = Quaternion.Euler(0.0f, yaw, 0.0f);
    }
}