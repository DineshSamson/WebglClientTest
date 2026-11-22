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

        transport.SetClientSecrets(
            "identity-number-refers-petersburg.trycloudflare.com"
        );

        transport.SetConnectionData(
            "identity-number-refers-petersburg.trycloudflare.com",
            443
        );

        networkManager.StartClient();
    }
}