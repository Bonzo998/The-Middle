using System;
using UnityEngine;

// Main controller for handling all communication between scripts. Only works as a middleman, does not handle any logic.
public class MainController : MonoBehaviour
{
    public static MainController Instance;

    [Header("Networking")]
    public NetworkStartUI networkStartUI;

    public NetworkController networkController;

    [Header("Player")]
    public PlayerMovement playerMovement;

    private void Awake() // check that all scripts are initialized before anything is called.
    {
        Instance = this;
    }

    public static event Action<ulong> OnPlayerSpawnRequest;

    public void RequestPlayerSpawn(ulong clientId)
    {
        OnPlayerSpawnRequest?.Invoke(clientId);
    }
}