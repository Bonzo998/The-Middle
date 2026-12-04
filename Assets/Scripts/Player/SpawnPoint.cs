using UnityEngine;
using Unity.Netcode;

public class SpawnPoint : MonoBehaviour
{
    public MainController Controller;
    public GameObject Owner;

    private void Start()
    {
        Controller = MainController.Instance; // get the instance of the MainController.
    }

    private void Update()
    {
    }
}