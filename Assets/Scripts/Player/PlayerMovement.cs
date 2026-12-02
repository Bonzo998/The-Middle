using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    public float speed = 5f;

    public float mouseSensitivity = 0.1f;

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
    }

    private void Update()
    {
        if (!IsOwner || Keyboard.current == null)
        {
            return;
        }

        float moveHorizontal = 0f;
        float moveVertical = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            moveHorizontal -= 1f;
        }

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            moveHorizontal += 1f;
        }

        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
        {
            moveVertical -= 1f;
        }

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
        {
            moveVertical += 1f;
        }

        Vector3 movement = new Vector3(moveHorizontal, 0f, moveVertical).normalized;
        transform.Translate(movement * speed * Time.deltaTime);

        // Camera logic
        if (Mouse.current != null && playerCamera != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            float mouseX = mouseDelta.x * mouseSensitivity;
            float mouseY = mouseDelta.y * mouseSensitivity;

            transform.Rotate(Vector3.up, mouseX);
            Camera.main.transform.Rotate(Vector3.left, mouseY);
        }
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

        AudioListener audioListener =
            playerCamera.GetComponent<AudioListener>();

        if (audioListener != null)
        {
            audioListener.enabled = isLocalPlayer;
        }
    }
}