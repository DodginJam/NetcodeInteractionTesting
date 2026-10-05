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

    private void OnDrawGizmos()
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

[Serializable]
public class CapsuleInteractionRayCaster : IInteractionRayCaster
{
    [field: SerializeField]
    public Transform InteractionTransform
    { get; private set; }

    [field: SerializeField]
    public float CapUpperOffset
    { get; private set; } = 1;

    [field: SerializeField]
    public float CapLowerOffset
    { get; private set; } = -1;

    [field: SerializeField]
    public float InteractionRadius
    { get; private set; } = 1;

    [field: SerializeField]
    public float InteractionDistance
    { get; private set; } = 2;

    [field: SerializeField]
    public int Priority
    { get; set; }

    public void FindInteractiveObjects(LayerMask layersToCheck, List<RayCastObjectFound> resultingList)
    {
        RaycastHit[] objectsHit = RayCastAndReturnHits(layersToCheck);

        FilterRayCastHits(objectsHit, resultingList);
    }

    /// <summary>
    /// Return the ray cast hits in a list.
    /// </summary>
    /// <param name="layersToCheck"></param>
    /// <returns></returns>
    public RaycastHit[] RayCastAndReturnHits(LayerMask layersToCheck)
    {
        return Physics.CapsuleCastAll(
            InteractionTransform.position + new Vector3(0, CapUpperOffset, 0),
            InteractionTransform.position + new Vector3(0, CapLowerOffset, 0),
            InteractionRadius, InteractionTransform.forward, InteractionDistance,
            layersToCheck
            );
    }

    /// <summary>
    /// Filter the ray cast for interactive objects and prevent duplicates.
    /// </summary>
    /// <param name="hits"></param>
    /// <param name="resultingList"></param>
    public void FilterRayCastHits(RaycastHit[] hits, List<RayCastObjectFound> resultingList)
    {
        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit objectToCheck = hits[i];

            // Filter out the objects that are not interactive.
            if (!objectToCheck.transform.TryGetComponent<IInteractive>(out IInteractive interactive))
            {
                continue;
            }

            // Check that the interactive object is not already in the list before it is added to prevent duplication.
            bool isAlreadyFound = false;
            for (int j = 0; j < resultingList.Count; j++)
            {
                if (objectToCheck.transform == resultingList[j].HitInformation.transform)
                {
                    isAlreadyFound = true;
                    break;
                }
            }

            if (!isAlreadyFound)
            {
                resultingList.Add(new RayCastObjectFound(Priority, objectToCheck, interactive));
            }
        }
    }

    public void DrawRays()
    {
        if (InteractionTransform == null)
            return;

        Vector3 origin = InteractionTransform.position;
        Vector3 direction = InteractionTransform.forward;

        Vector3 upperPoint = origin + Vector3.up * CapUpperOffset;
        Vector3 lowerPoint = origin + Vector3.up * CapLowerOffset;

        Vector3 upperEndPoint = upperPoint + direction * InteractionDistance;
        Vector3 lowerEndPoint = lowerPoint + direction * InteractionDistance;

        // Starting capsule
        DrawCapsule(upperPoint, lowerPoint);

        // Ending capsule
        DrawCapsule(upperEndPoint, lowerEndPoint);

        // Swept volume
        Vector3 rightOffset = InteractionTransform.right * InteractionRadius;
        Vector3 forwardOffset = direction * InteractionRadius;

        Gizmos.DrawLine(upperPoint + rightOffset, upperEndPoint + rightOffset);
        Gizmos.DrawLine(upperPoint - rightOffset, upperEndPoint - rightOffset);

        Gizmos.DrawLine(upperPoint + forwardOffset, upperEndPoint + forwardOffset);
        Gizmos.DrawLine(upperPoint - forwardOffset, upperEndPoint - forwardOffset);

        Gizmos.DrawLine(lowerPoint + rightOffset, lowerEndPoint + rightOffset);
        Gizmos.DrawLine(lowerPoint - rightOffset, lowerEndPoint - rightOffset);

        Gizmos.DrawLine(lowerPoint + forwardOffset, lowerEndPoint + forwardOffset);
        Gizmos.DrawLine(lowerPoint - forwardOffset, lowerEndPoint - forwardOffset);
    }

    private void DrawCapsule(Vector3 upperPoint, Vector3 lowerPoint)
    {
        Gizmos.DrawWireSphere(upperPoint, InteractionRadius);
        Gizmos.DrawWireSphere(lowerPoint, InteractionRadius);

        Vector3 rightOffset = InteractionTransform.right * InteractionRadius;
        Vector3 forwardOffset = InteractionTransform.forward * InteractionRadius;

        Gizmos.DrawLine(upperPoint + rightOffset, lowerPoint + rightOffset);
        Gizmos.DrawLine(upperPoint - rightOffset, lowerPoint - rightOffset);

        Gizmos.DrawLine(upperPoint + forwardOffset, lowerPoint + forwardOffset);
        Gizmos.DrawLine(upperPoint - forwardOffset, lowerPoint - forwardOffset);
    }
}

public interface IInteractionRayCaster
{
    public int Priority
    { get; set; }

    public void FindInteractiveObjects(LayerMask layersToCheck, List<RayCastObjectFound> resultingList);
}

public struct RayCastObjectFound
{
    public int Priority
    { get; private set; }

    public RaycastHit HitInformation
    { get; private set; }

    public IInteractive Interactive
    { get; private set; }

    public RayCastObjectFound(int priority, RaycastHit hitInformation, IInteractive interactive)
    {
        Priority = priority;
        HitInformation = hitInformation;
        Interactive = interactive;
    }
}
