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
        Vector3 decoded = PositionCompressor.Decompress(data);
        movement.ApplyRemotePosition(decoded);
    }
}