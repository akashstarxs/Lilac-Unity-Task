using System;

public static class ServerSimulator
{
    // Simulated server broadcast event
    public static event Action<byte[]> OnServerBroadcast;

    // Called by local player (client → server)
    public static void ReceiveFromClient(byte[] data)
    {
        // Server could validate, throttle, modify, etc.
        BroadcastToClients(data);
    }

    // Server → remote clients
    private static void BroadcastToClients(byte[] data)
    {
        OnServerBroadcast?.Invoke(data);
    }
}