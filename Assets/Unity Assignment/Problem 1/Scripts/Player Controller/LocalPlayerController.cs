using UnityEngine;

public class LocalPlayerController : BasePlayerController
{
    void Update()
    {
        HandleInput();
        SendPositionToServer();
    }

    void HandleInput()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        movement.MoveLocal(new Vector3(h, 0, v));
    }

    void SendPositionToServer()
    {
        byte[] compressed = PositionCompressor.Compress(movement.GetLocalPosition());
        ServerSimulator.ReceiveFromClient(compressed);
    }
}