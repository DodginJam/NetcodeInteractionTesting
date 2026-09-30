using UnityEngine;

public interface IInteractive
{
    public void OnInteract(InteractionController interactionController);

    public Vector3 GetPosition();
}
