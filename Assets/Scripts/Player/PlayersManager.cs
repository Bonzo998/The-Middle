using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;
using System;

public class PlayersManager : MonoBehaviour
{
    public MainController Controller;

    private GameObject[] players;

    public GameObject localPlayer;
    public GameObject[] spawnPoints;
    public List<GameObject> availableSpawnPoints = new List<GameObject>();

    // Class to store player data
    [Serializable]
    public class PlayerData
    {
        public ulong clientId;
        public string playerName;
        public GameObject playerObject;
        public GameObject spawnPoint;
    }

    // dictionary to search for player class using clientId as the key
    private Dictionary<ulong, PlayerData>
        playerList = new Dictionary<ulong, PlayerData>();

    private void OnEnable()
    {
        MainController.OnPlayerSpawnRequest += SpawnPlayer;
    }

    private void OnDisable()
    {
        MainController.OnPlayerSpawnRequest -= SpawnPlayer;
    }

    private void SpawnPlayer(ulong clientId)
    {
        // register local player
        NetworkObject playerObj = NetworkManager.Singleton.SpawnManager.GetPlayerNetworkObject(clientId);
        localPlayer = playerObj.gameObject;

        if (spawnPoints.Length <= 0)
        {
            Debug.LogError("No spawn points found.");
            return;
        }

        if (playerList.ContainsKey(clientId)) // checking if the player has an entry in the player list
        {
            localPlayer.transform.position = playerList[clientId].spawnPoint.transform.position;
        }
        else // if not, assign a random spawn point and store it in the dictionary
        {
            if (availableSpawnPoints.Count <= 0)
            {
                Debug.LogError("No available spawn points left.");
                return;
            }

            // change playername to their player number, in order of connection then change the gameobject name to the playername
            localPlayer.name = "Player" + (playerList.Count);

            int randomIndex = UnityEngine.Random.Range(0, availableSpawnPoints.Count);
            GameObject chosenSpawnPoint = availableSpawnPoints[randomIndex];

            localPlayer.transform.position = chosenSpawnPoint.transform.position;

            Debug.Log("Player: " + localPlayer.name + " spawned at: " + chosenSpawnPoint.name);

            AssignPlayerEntry(clientId, localPlayer, chosenSpawnPoint);
            availableSpawnPoints.Remove(chosenSpawnPoint);
        }
    }

    private void AssignPlayerEntry(ulong clientId, GameObject player, GameObject spawnPoint)
    {
        playerList[clientId] = new PlayerData
        {
            clientId = clientId,
            playerName = player.name,
            playerObject = player,
            spawnPoint = spawnPoint
        };
    }

    private void Start()
    {
        Controller = MainController.Instance; // get the instance of the MainController.
        spawnPoints = GameObject.FindGameObjectsWithTag("PlayerSpawnPoint");
        availableSpawnPoints.AddRange(spawnPoints);
    }

    private void Update()
    {
    }
}