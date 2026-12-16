using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    public MainController Controller;
    public float speed = 5f;
    private float jumpHeight = 1.5f;
    private float gravity = -9.81f;
    private float pitch = 0f;
    private float sensitivity = 0.2f;

    public CharacterController characterController;
    private Vector3 velocity;
    private bool isGrounded;

    [Header("Input Actions")]
    public InputActionReference moveAction;

    public InputActionReference lookAction;

    public InputActionReference jumpAction;

    [SerializeField] private Camera playerCamera;

    private void Start()
    {
        if (IsClient)
        {
            GetComponentInChildren<Renderer>().material.color = Color.green;
        }
        if (IsHost)
        {
            GetComponentInChildren<Renderer>().material.color = Color.darkRed;
        }

        // Get Controllers
        Controller = MainController.Instance;
        characterController = gameObject.AddComponent<CharacterController>();

        // Enable input actions
        moveAction.action.Enable();
        jumpAction.action.Enable();
        lookAction.action.Enable();
    }

    private void Update()
    {
        if (!IsOwner || Keyboard.current == null)
        {
            return;
        }

        isGrounded = characterController.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = 0f; // make sure player is groudned
        }

        // input
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 move = new Vector3(input.x, 0, input.y);
        move = Vector3.ClampMagnitude(move, 1f);
        move = transform.TransformDirection(move); // convert to world space

        if (move != Vector3.zero) // move if there is input
        {
            characterController.Move(move * speed * Time.deltaTime);
        }

        // jump
        if (jumpAction.action.triggered && isGrounded)
        {
            velocity.y += Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // apply gravity
        velocity.y += gravity * Time.deltaTime;

        Vector3 combinedVector = (move * speed) + (velocity.y * Vector3.up);
        characterController.Move(combinedVector * Time.deltaTime);

        // look
        Vector2 look = lookAction.action.ReadValue<Vector2>() * sensitivity;
        transform.Rotate(0f, look.x, 0f); // rotate player around y-axis
        pitch = Mathf.Clamp(pitch - look.y, -90f, 90f); // clamp pitch to avoid flipping
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f); // rotate camera around x-axis
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>(true);
        }

        if (playerCamera == null)
        {
            Debug.LogError($"No camera found for {name}.", this);
            return;
        }

        bool isLocalPlayer = IsOwner;

        playerCamera.gameObject.SetActive(isLocalPlayer);
        Cursor.lockState = isLocalPlayer ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !isLocalPlayer;
    }
}