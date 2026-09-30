using UnityEngine;

public class Interactive : MonoBehaviour, IInteractive
{
    public void OnInteract(InteractionController interactionController)
    {
        Debug.Log($"{transform.name} has been interacted.");
        transform.gameObject.SetActive(false);
        interactionController.RemoveFromObjectsNearby(this);
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }
}
