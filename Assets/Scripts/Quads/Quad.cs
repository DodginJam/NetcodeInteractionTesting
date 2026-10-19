// Ignore Spelling: Boid Boids Interactable

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Representation of a space partition - tracks the objects found within as a leaf, or contains sub-divisions of further quads upon a threshold of objects contained exceeded.
/// </summary>
public class Quad
{
    private Vector3 WorldCenterPosition
    { get; set; }

    private float Length
    { get; set; }

    private float Extents
    { get; set; }

    private Quad[] SubQuads
    { get; set; }

    private int MinObjectsForDivision
    { get; set; }

    private List<Boid> ObjectsWithin
    { get; set; }

    private bool IsLeafNode
    { get; set; }

    private Quad Parent
    { get; set; }

    private Vector2 ConfinesX
    { get; set; }

    private Vector2 ConfinesZ
    { get; set; }


    /// <summary>
    /// Checks the position of the boids and number of boids lying with the bounds of the quad - depending on quantity found, becomes a leaf node or becomes a parent and uses recursion to check within it's own sub-divisions.
    /// </summary>
    /// <param name="boidWithinBranchAbove"></param>
    /// <param name="manager"></param>
    public void ProcessObjectsWithin(List<Boid> boidWithinBranchAbove, QuadTreeManager manager, Quad parent)
    {
        Refresh();

        // Loop over the boids.
        for (int i = 0; i < boidWithinBranchAbove.Count; i++)
        {
            // Add to list of current boids found within.
            if (IsPositionInConfines(boidWithinBranchAbove[i].transform.position))
            {
                ObjectsWithin.Add(boidWithinBranchAbove[i]);
            }
        }

        // If the boids exceeds the limit for a leaf node, then set status as a branch and sub-divide into further quads.
        if (ObjectsWithin.Count >= MinObjectsForDivision)
        {
            SetAsBranchNode();

            // Each sub-division then engages in its own check against boids found within.
            foreach (Quad quad in SubQuads)
            {
                quad.ProcessObjectsWithin(ObjectsWithin, manager, this);
            }
        }
        else // When the limit is not exceeded, allow node to become leaf node and add the found boids to its internal list.
        {
            SetAsLeafNode(manager);
        }

        if (parent != null && Parent == null)
        {
            Parent = parent;
        }

        manager.AddToAllQuadsList(this);
    }

    /// <summary>
    /// Set as a leaf node - no internal sub quads and a list of the boids found within.
    /// </summary>
    /// <param name="objectsWithin"></param>
    void SetAsLeafNode(QuadTreeManager manager)
    {
        IsLeafNode = true;
        manager.AddToLeafNodesList(this);
    }

    /// <summary>
    /// Set as a branch node, no objects contains within the internal list, instead the sub quads are created for their own checking of boids within.
    /// </summary>
    void SetAsBranchNode()
    {
        // If no sub-divisions exits already, create them.
        if (SubQuads == null)
        {
            SubQuads = CreateSubQuads();
        }
    }

    /// <summary>
    /// Creates sub-quads even spaced and divided within the parent (this) quad.
    /// </summary>
    /// <returns></returns>
    Quad[] CreateSubQuads()
    {
        Quad[] subQuads = new Quad[4];

        subQuads[0] = new Quad(WorldCenterPosition + new Vector3(Extents / 2, 0, Extents / 2), Extents, MinObjectsForDivision);
        subQuads[1] = new Quad(WorldCenterPosition + new Vector3(Extents / 2, 0, -Extents / 2), Extents, MinObjectsForDivision);
        subQuads[2] = new Quad(WorldCenterPosition + new Vector3(-Extents / 2, 0, -Extents / 2), Extents, MinObjectsForDivision);
        subQuads[3] = new Quad(WorldCenterPosition + new Vector3(-Extents / 2, 0, Extents / 2), Extents, MinObjectsForDivision);

        return subQuads;
    }

    /// <summary>
    /// Check the passed world space vector as whether it is contained within the world space of the quad.
    /// </summary>
    /// <param name="positionToCheck"></param>
    /// <returns></returns>
    public bool IsPositionInConfines(Vector3 positionToCheck)
    {
        bool withinXAxis = GetConfinesX().x < positionToCheck.x && GetConfinesX().y > positionToCheck.x;

        if (!withinXAxis)
        {
            return false;
        }

        bool withinZAxis = GetConfinesZ().x < positionToCheck.z && GetConfinesZ().y > positionToCheck.z;

        if (!withinZAxis)
        {
            return false;
        }

        return true;
    }

    Vector2 GetConfinesX()
    {
        if (ConfinesX == null || ConfinesX == Vector2.zero)
        {
            ConfinesX = new Vector2(WorldCenterPosition.x - Extents, WorldCenterPosition.x + Extents);
        }

        return ConfinesX;
    }

    Vector2 GetConfinesZ()
    {
        if (ConfinesZ == null || ConfinesZ == Vector2.zero)
        {
            ConfinesZ = new Vector2(WorldCenterPosition.z - Extents, WorldCenterPosition.z + Extents);
        }

        return ConfinesZ;
    }

    public Quad(Vector3 worldPosition, float length, int minObjectsForDivision)
    {
        WorldCenterPosition = new Vector3(worldPosition.x, 0, worldPosition.z);
        Length = length;
        MinObjectsForDivision = minObjectsForDivision;
        Extents = Length / 2f;
        SubQuads = null;
        ObjectsWithin = new List<Boid>();
        IsLeafNode = false;
    }

    /// <summary>
    /// Called in OnGizmos, draws the quads in the editor.
    /// </summary>
    public void DrawQuad()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(WorldCenterPosition, new Vector3(Length, 0, Length));

        if (IsLeafNode)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(WorldCenterPosition + new Vector3(-Extents, 0, -Extents), WorldCenterPosition + new Vector3(Extents, 0, Extents));
            Gizmos.DrawLine(WorldCenterPosition + new Vector3(Extents, 0, -Extents), WorldCenterPosition + new Vector3(-Extents, 0, Extents));
        }
    }

    public void Refresh()
    {
        IsLeafNode = false;
        ObjectsWithin?.Clear();
    }

    public void CheckQuadsForInteractableBoids(Boid boidToCheck, List<Boid> listOfBoidsToCheckForValidity)
    {
        Vector2 boidPosition2D = new Vector2(boidToCheck.transform.position.x, boidToCheck.transform.position.z);

        Vector2 cloestPointOnQuad = new Vector2(
            Mathf.Clamp(boidPosition2D.x, GetConfinesX().x, GetConfinesX().y),
            Mathf.Clamp(boidPosition2D.y, GetConfinesZ().x, GetConfinesZ().y)
            );

        // Check if the boundaries of the boid interaction radius lies within the quad area.
        bool doesQuadAndBoundInteractionRadiusOverlap = (boidPosition2D - cloestPointOnQuad).sqrMagnitude <= BoidManager.Instance.BoidRadiusOfInteraction * BoidManager.Instance.BoidRadiusOfInteraction;

        if (!doesQuadAndBoundInteractionRadiusOverlap)
        {
            return;
        }

        if (IsLeafNode)
        {
            listOfBoidsToCheckForValidity.AddRange(this?.ObjectsWithin);
        }
        else
        {
            if (SubQuads != null)
            {
                foreach (Quad quad in SubQuads)
                {
                    quad.CheckQuadsForInteractableBoids(boidToCheck, listOfBoidsToCheckForValidity);
                }
            }
        }
    }
}
