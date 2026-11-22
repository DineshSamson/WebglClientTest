
using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class DedicatedServerBootstrap : MonoBehaviour
{
    [SerializeField] private ushort port = 7777;

    private void Start()
    {
#if UNITY_SERVER

        var networkManager = NetworkManager.Singleton;

        var transport =
            networkManager.GetComponent<UnityTransport>();

        // Enable WebSocket networking
        transport.UseWebSockets = true;

        // Local testing without TLS
        transport.UseEncryption = false;

        // Listen on all network interfaces
        transport.SetConnectionData(
            "127.0.0.1",
            port,
            "0.0.0.0"
        );

        bool started = networkManager.StartServer();

        if (started)
        {
            Debug.Log("Dedicated Server Started!");
            Debug.Log("Listening on port: " + port);
        }
        else
        {
            Debug.LogError("Failed to start Dedicated Server!");
        }

#endif
    }
}
