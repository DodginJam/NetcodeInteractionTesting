using System.Collections.Generic;
using UnityEngine;

public class InteractionController : MonoBehaviour
{
    public List<IInteractive> InteractiveObjectsNearby
    { get; private set; } = new List<IInteractive>();

    /// <summary>
    /// Returns whether the interaction was successful.
    /// </summary>
    /// <returns></returns>
    public bool FindInteractiveObject(out IInteractive interactiveFound)
    {
        interactiveFound = null;

        if (InteractiveObjectsNearby != null && InteractiveObjectsNearby.Count > 0)
        {
            interactiveFound = FindNearestInteractableObject(InteractiveObjectsNearby);
        }

        return interactiveFound != null;
    }

    public void AddToObjectsNearby(IInteractive interactiveObject)
    {
        InteractiveObjectsNearby.Add(interactiveObject);
    }

    public void RemoveFromObjectsNearby(IInteractive interactiveObject)
    {
        InteractiveObjectsNearby.Remove(interactiveObject);
    }

    IInteractive FindNearestInteractableObject(List<IInteractive> interactivesList)
    {
        IInteractive nearestInteractiveObject = null;
        float smallestDistance = float.MaxValue;

        for (int i = 0; i < interactivesList.Count; i++)
        {
            float distanceToCheck = Vector3.Distance(transform.position, interactivesList[i].GetPosition());
            if (distanceToCheck < smallestDistance)
            {
                nearestInteractiveObject = interactivesList[i];
                smallestDistance = distanceToCheck;
            }
        }

        return nearestInteractiveObject;
    }
}
