using UnityEngine;
using Unity.Netcode;
using UnityEditor.ShaderGraph.Internal;

public class NetworkStartUI : MonoBehaviour
{
    public MainController Controller;
    private GameObject[] spawnPoints;

    [SerializeField]
    public Canvas canvas;

    private void Awake()
    {
        Controller = MainController.Instance; // get the instance of the MainController.
    }

    private void RequestPlayerSpawn(ulong clientId)
    {
        Controller.RequestPlayerSpawn(clientId); // sends a request to the MainController to spawn a player.
    }

    private void Start()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        } // Subscribe to the OnClientConnectedCallback event.
    }

    private void OnClientConnected(ulong clientId)
    {
        RequestPlayerSpawn(clientId); // requests player spawn when a client connects to the server.
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        } // Unsubscribe from the event when disabled
    }

    private void OnGUI()
    {
        if (NetworkManager.Singleton == null)
        {
            return;
        }
        float w = Screen.width, h = Screen.height;
        float x = w / 2 - 100;
        float y = h / 2 - 50;

        if (!NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
        {
            if (GUI.Button(new Rect(x, y, 200, 50), "Host"))
            {
                NetworkManager.Singleton.StartHost();
            }
            if (GUI.Button(new Rect(x, y + 60, 200, 50), "Client"))
            {
                NetworkManager.Singleton.StartClient();
            }
        }
    }
}