using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private LayerMask interactLayer;

    private void OnCollisionEnter(Collision collision)
    {
        if (((1 << collision.gameObject.layer) & interactLayer) != 0)
            OnInteract(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & interactLayer) != 0)
            OnInteract(other.gameObject);
    }

    protected virtual void OnInteract(GameObject other) { }
}

