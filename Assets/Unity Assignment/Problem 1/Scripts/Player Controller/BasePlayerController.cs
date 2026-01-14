using UnityEngine;

public abstract class BasePlayerController : MonoBehaviour
{
    protected PlayerMovement movement;

    protected virtual void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        if (movement == null)
        {
            Debug.LogError("PlayerMovement component missing.");
        }
    }
}