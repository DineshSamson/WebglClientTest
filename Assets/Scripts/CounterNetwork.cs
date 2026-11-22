
using UnityEngine;
using Unity.Netcode;
using TMPro;

public class CounterNetwork : NetworkBehaviour
{
    public NetworkVariable<int> Counter =
        new NetworkVariable<int>(
            0,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public TMP_Text counterText;

    public override void OnNetworkSpawn()
    {
        Counter.OnValueChanged += OnCounterChanged;

        Debug.Log("Counter Network Spawned");
    }

    public override void OnNetworkDespawn()
    {
        Counter.OnValueChanged -= OnCounterChanged;
    }

    public void RequestIncrement()
    {
        if (!IsClient)
            return;

        IncrementRequestRpc();
    }

    [Rpc(SendTo.Server, RequireOwnership = false)]
    private void IncrementRequestRpc(
        RpcParams rpcParams = default)
    {
        if (!IsServer)
            return;

        ulong sender = rpcParams.Receive.SenderClientId;

        Debug.Log("Increment requested by: " + sender);

        // Only server changes the value.
        Counter.Value++;

        Debug.Log("Server Counter: " + Counter.Value);
    }

    private void OnCounterChanged(int previous, int current)
    {
        counterText.text = current.ToString();
        Debug.Log("Counter changed: " + current);
    }
}
