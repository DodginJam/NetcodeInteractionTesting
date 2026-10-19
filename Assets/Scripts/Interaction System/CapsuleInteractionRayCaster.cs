using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CapsuleInteractionRayCaster : IInteractionRayCaster
{
    [field: SerializeField]
    public Transform InteractionTransform
    { get; private set; }

    [field: SerializeField]
    public float HorizontalOffset
    { get; private set; }

    [field: SerializeField]
    public float CapsuleRayCastHeightUpper
    { get; private set; } = 1;

    [field: SerializeField]
    public float CapsuleRayCastHeightLower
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
            InteractionTransform.position + new Vector3(0, CapsuleRayCastHeightUpper, 0),
            InteractionTransform.position + new Vector3(0, CapsuleRayCastHeightLower, 0),
            InteractionRadius, GetDirection(), InteractionDistance,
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

            // CheckQuadsForInteractableBoids that the interactive object is not already in the list before it is added to prevent duplication.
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
        Vector3 direction = GetDirection();

        Vector3 upperPoint = origin + Vector3.up * CapsuleRayCastHeightUpper;
        Vector3 lowerPoint = origin + Vector3.up * CapsuleRayCastHeightLower;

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

    Vector3 GetDirection()
    {
        return InteractionTransform.rotation * Quaternion.AngleAxis(HorizontalOffset, InteractionTransform.up) * Vector3.forward;
    }
}