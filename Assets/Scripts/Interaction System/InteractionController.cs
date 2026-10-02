using System;
using System.Collections.Generic;
using UnityEngine;

public class InteractionController : MonoBehaviour
{
    [field: SerializeField]
    public CapsuleInteractionRayCaster ForwardRayCaster
    {  get; private set; }

    [field: SerializeField]
    public CapsuleInteractionRayCaster LeftRayCaster
    { get; private set; }

    [field: SerializeField]
    public CapsuleInteractionRayCaster RightRayCaster
    { get; private set; }

    public List<IInteractive> InteractiveObjectsNearby
    { get; private set; } = new List<IInteractive>();

    [field: SerializeField]
    public LayerMask LayersToCheck
    {  get; private set; }

    private void Update()
    {
        ForwardRayCaster.CastRay(LayersToCheck);
        LeftRayCaster.CastRay(LayersToCheck);
        RightRayCaster.CastRay(LayersToCheck);
    }

    private void OnDrawGizmos()
    {
        ForwardRayCaster.DrawRays();
        LeftRayCaster.DrawRays();
        RightRayCaster.DrawRays();
    }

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

[Serializable]
public class AreaInteractionRayCaster : IInteractionRayCaster
{
    public void CastRay(LayerMask layersToCheck)
    {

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

    public void CastRay(LayerMask layersToCheck)
    {
        RaycastHit[] hitObjects = Physics.CapsuleCastAll(InteractionTransform.position + new Vector3(0, CapUpperOffset, 0), InteractionTransform.position + new Vector3(0, CapLowerOffset, 0), InteractionRadius, InteractionTransform.forward, InteractionDistance, layersToCheck);

        for (int i = 0; i < hitObjects.Length; i++)
        {
            Vector3 collisionPoint = hitObjects[i].transform.position;
            // Debug.DrawLine(InteractionTransform.position, collisionPoint, Color.yellow, Time.deltaTime);
        }

        // Debug.Log($"Number of collisions for {this.ToString()}: {hitObjects.Length}");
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
    public void CastRay(LayerMask layersToCheck);
}
