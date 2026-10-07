using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InteractionController : MonoBehaviour
{
    [field: SerializeField]
    public Dictionary<string, CapsuleInteractionRayCaster> RayCasters
    {  get; private set; }

    public List<IInteractive> InteractiveObjectsNearby
    { get; private set; } = new List<IInteractive>();

    public List<RayCastObjectFound> RayCastFoundObjects
    { get; private set; } = new List<RayCastObjectFound>();

    [field: SerializeField]
    public LayerMask LayersToCheck
    {  get; private set; }

    private void Update()
    {
        OnUpdate();
    }

    void OnUpdate()
    {
        RayCastFoundObjects.Clear();
        InteractiveObjectsNearby.Clear();

        foreach (var raycaster in RayCasters)
        {
            raycaster.Value.FindInteractiveObjects(LayersToCheck, RayCastFoundObjects);
        }

        RayCastFoundObjects.Sort((RayCastObjectFound obj1, RayCastObjectFound obj2) =>
        {
            int priorityComparison = obj1.Priority.CompareTo(obj2.Priority);

            if (priorityComparison != 0)
            {
                return priorityComparison;
            }
            else
            {
                return obj1.HitInformation.distance.CompareTo(obj2.HitInformation.distance);
            }
        });

        InteractiveObjectsNearby = RayCastFoundObjects.Select(element => element.Interactive).ToList<IInteractive>();
    }

    private void OnDrawGizmosSelected()
    {
        foreach (var raycaster in RayCasters)
        {
            raycaster.Value.DrawRays();
        }
    }

    /// <summary>
    /// Returns whether an object was found and provides the object that was found.
    /// </summary>
    /// <returns></returns>
    public bool GetNearestInteractiveObject(out IInteractive interactiveFound)
    {
        interactiveFound = null;

        if (InteractiveObjectsNearby != null && InteractiveObjectsNearby.Count > 0)
        {
            interactiveFound = InteractiveObjectsNearby[0];
        }

        return interactiveFound != null;
    }
}
