
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class NetworkTestController : MonoBehaviour
{
    public string serverAddress = "127.0.0.1";
    public ushort port = 7777;

    private UnityTransport transport;

    private void Awake()
    {
        transport = FindFirstObjectByType<UnityTransport>();
    }

    public void StartDedicatedServer()
    {
        transport.UseWebSockets = true;
        transport.UseEncryption = false;

        transport.SetConnectionData(
            "127.0.0.1",
            port,
            "0.0.0.0"
        );

        NetworkManager.Singleton.StartServer();

        Debug.Log("Dedicated server started");
    }

    public void ConnectClient()
    {
        transport.UseWebSockets = true;
        transport.UseEncryption = false;

        transport.SetConnectionData(
    "127.0.0.1",
    7777
);

        NetworkManager.Singleton.StartClient();

        Debug.Log("Connecting to server...");
    }
}
