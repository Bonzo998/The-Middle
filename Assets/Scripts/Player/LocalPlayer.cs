using UnityEngine;
using Unity.Netcode;

public class LocalPlayer : MonoBehaviour
{
    public MainController Controller;

    private ulong clientId;
    private string playerName;

    private void Start()
    {
        Controller = MainController.Instance;
    }

    private void Update()
    {
    }
}