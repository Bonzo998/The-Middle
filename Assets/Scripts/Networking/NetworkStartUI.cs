using UnityEngine;
using Unity.Netcode;
using UnityEditor.ShaderGraph.Internal;

public class NetworkStartUI : MonoBehaviour
{
    private void OnGUI()
    {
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
            if (GUI.Button(new Rect(x, y + 120, 200, 50), "Server"))
            {
                NetworkManager.Singleton.StartServer();
            }
        }
    }
}