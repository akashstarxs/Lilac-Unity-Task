using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float smoothSpeed = 10f;

    private Vector3 remoteTargetLocal;
    private bool useSmoothing;

    void Update()
    {
        if (useSmoothing)
        {
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                remoteTargetLocal,
                smoothSpeed * Time.deltaTime
            );
        }
    }

    // Called by LOCAL controller
    public void MoveLocal(Vector3 input)
    {
        transform.localPosition += input * moveSpeed * Time.deltaTime;
    }

    // Called by REMOTE controller (simulated server update)
    public void ApplyRemoteLocalPosition(Vector3 localPos)
    {
        remoteTargetLocal = localPos;
        useSmoothing = true;
    }

    public Vector3 GetLocalPosition()
    {
        return transform.localPosition;
    }
}