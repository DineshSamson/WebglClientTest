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
        transport.UseEncryption = true;

        // Cloudflare hostname for the secure WebGL connection
        transport.SetClientSecrets(
            "wallpapers-florida-desire-motherboard.trycloudflare.com"
        );

        // Use an IPv4 address here, not the hostname.
        // WebGL uses the hostname supplied above.
        transport.SetConnectionData("127.0.0.1", 443);

        networkManager.StartClient();
    }
}