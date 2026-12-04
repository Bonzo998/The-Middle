using UnityEngine;
using Unity.Netcode;

public class PlayersManager : MonoBehaviour
{
    public MainController Controller;

    private GameObject[] players;

    public GameObject localPlayer;
    public Transform[] spawnPoints;

    private void OnEnable()
    {
        MainController.OnPlayerSpawnRequest += SpawnPlayer;
    }

    private void OnDisable()
    {
        MainController.OnPlayerSpawnRequest -= SpawnPlayer;
    }

    private void SpawnPlayer()
    {
        // register local player
        NetworkObject playerObj = NetworkManager.Singleton.SpawnManager.GetLocalPlayerObject();
        localPlayer = playerObj.gameObject;

        GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("playerSpawnPoint");

        if (spawnPoints.Length <= 0)
        {
            Debug.LogError("No spawn points found.");
            return;
        }

        int randomIndex = Random.Range(0, spawnPoints.Length);
        GameObject chosenSpawnPoint = spawnPoints[randomIndex];
    }

    private void Start()
    {
    }

    private void Update()
    {
    }
}