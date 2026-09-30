using UnityEngine;

public class InteractionArea : MonoBehaviour
{
    public InteractionController InteractionController
    { get; private set; }

    private void Awake()
    {
        InteractionController = GetComponentInParent<InteractionController>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.transform.root.TryGetComponent<IInteractive>(out IInteractive foundInteractive))
        {
            InteractionController.AddToObjectsNearby(foundInteractive);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.transform.root.TryGetComponent<IInteractive>(out IInteractive foundInteractive))
        {
            InteractionController.RemoveFromObjectsNearby(foundInteractive);
        }
    }
}
