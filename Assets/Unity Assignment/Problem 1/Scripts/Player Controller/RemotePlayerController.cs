using UnityEngine;

public class RemotePlayerController : BasePlayerController
{
    void OnEnable()
    {
        ServerSimulator.OnServerBroadcast += OnServerUpdate;
    }

    void OnDisable()
    {
        ServerSimulator.OnServerBroadcast -= OnServerUpdate;
    }

    private void OnServerUpdate(byte[] data)
    {
        Vector3 decodedLocal = PositionCompressor.Decompress(data);
        movement.ApplyRemoteLocalPosition(decodedLocal);
    }
}