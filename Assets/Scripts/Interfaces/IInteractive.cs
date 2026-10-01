// Ignore Spelling: Deactive

using System;
using UnityEngine;

public interface IInteractive
{
    public void Interact(InteractionController interactionController);

    public Vector3 GetPosition();

    public event Action<InteractionStatus> OnActiveStatus;

    public enum InteractionStatus
    {
        Deactive,
        Active
    }
}
