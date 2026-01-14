using UnityEngine;

public abstract class BasePlayerController : MonoBehaviour
{
    [SerializeField]
    protected PlayerMovement movement;

    protected virtual void Awake()
    {
        if (movement == null)
        {
            Debug.LogError(
                $"{gameObject.name}: PlayerMovement reference not assigned in inspector."
            );
        }
    }
}