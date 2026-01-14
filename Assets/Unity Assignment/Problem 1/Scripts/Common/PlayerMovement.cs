using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float smoothSpeed = 10f;

    private Vector3 remoteTarget;
    private bool useSmoothing;

    void Update()
    {
        if (useSmoothing)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                remoteTarget,
                smoothSpeed * Time.deltaTime
            );
        }
    }

   
    public void MoveLocal(Vector3 input)
    {
        Vector3 move = input * moveSpeed * Time.deltaTime;
        transform.position += move;
    }

   
    public void ApplyRemotePosition(Vector3 position)
    {
        remoteTarget = position;
        useSmoothing = true;
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }
}
