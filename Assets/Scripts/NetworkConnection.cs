using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class NetworkConnection : MonoBehaviour
{
    public void ConnectToServer()
    {
        var networkManager = NetworkManager.Singleton;
        var transport = networkManager.GetComponent<UnityTransport>();

        transport.UseWebSockets = true;
        transport.SetConnectionData("127.0.0.1", 7777);

        networkManager.StartClient();
    }
}