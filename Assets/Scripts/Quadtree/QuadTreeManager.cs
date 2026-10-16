// Ignore Spelling: Boid Boids

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class QuadTreeManager : MonoBehaviour
{
    [field: SerializeField, Min(1)]
    public float RootLength
    { get; private set; } = 100f;

    public BoidManager BoidManager
    { get; private set; }

    [field: SerializeField, Min(1)]
    public int MinObjectsForDivision
    { get; private set; } = 4;

    private Quad RootQuad
    { get; set; }

    public List<Quad> AllQuads
    { get; private set; } = new List<Quad>();

    public List<Quad> LeafNodes
    { get; private set; } = new List<Quad>();

    private void Awake()
    {
        if (BoidManager == null)
        {
            if (TryGetComponent<BoidManager>(out BoidManager boidManager))
            {
                BoidManager = boidManager;  
            }
            else
            {
                Debug.LogError("No Boid Manager has been assigned");
            }
        }

        RootQuad = new Quad(transform.position, RootLength, MinObjectsForDivision);
    }

    // Update is called once per frame
    void Update()
    {
        AllQuads.Clear();
        LeafNodes.Clear();
        RootQuad.FindObjectsWithin(BoidManager.AllBoids, this, null);
    }

    private void OnDrawGizmos()
    {
        if (EditorApplication.isPlaying)
        {
            //Debug.ClearDeveloperConsole();
            //Debug.Log($"Number of Leaf Nodes: {LeafNodes.Count}");

            foreach (Quad quad in AllQuads)
            {
                quad.DrawQuad();
            }
        }
    }
}

/// <summary>
/// Representation of a space partition - tracks the objects found within as a leaf, or contains sub-divisions of further quads upon a threshold of objects contained exceeded.
/// </summary>
public class Quad
{
    public Vector3 WorldCenterPosition
    { get; private set; }

    public float Length
    { get; private set; }

    public float Extents
    { get; private set; }

    public Quad[] SubQuads
    { get; private set; }

    public int MinObjectsForDivision
    { get; private set; }

    public List<Boid> ObjectsWithin
    { get; private set; }

    public bool IsLeafNode
    { get; private set; }

    public Quad Parent
    { get; private set; }


    /// <summary>
    /// Checks the position of the boids and number of boids lying with the bounds of the quad - depending on quantity found, becomes a leaf node or becomes a parent and uses recursion to check within it's own sub-divisions.
    /// </summary>
    /// <param name="boidWithinBranchAbove"></param>
    /// <param name="manager"></param>
    public void FindObjectsWithin(List<Boid> boidWithinBranchAbove, QuadTreeManager manager, Quad parent)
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
                quad.FindObjectsWithin(ObjectsWithin, manager, this);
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

        manager.AllQuads.Add(this);
    }

    /// <summary>
    /// Set as a leaf node - no internal sub quads and a list of the boids found within.
    /// </summary>
    /// <param name="objectsWithin"></param>
    void SetAsLeafNode(QuadTreeManager manager)
    {
        IsLeafNode = true;
        manager.LeafNodes.Add(this);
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
    bool IsPositionInConfines(Vector3 positionToCheck)
    {
        float xSmall = WorldCenterPosition.x - Extents;
        float xBig = WorldCenterPosition.x + Extents;

        float zSmall = WorldCenterPosition.z - Extents;
        float zBig = WorldCenterPosition.z + Extents;

        bool withinXAxis = xSmall < positionToCheck.x && xBig > positionToCheck.x;

        if (!withinXAxis)
        {
            return false;
        }

        bool withinZAxis = zSmall < positionToCheck.z && zBig > positionToCheck.z;

        if (!withinZAxis)
        {
            return false;
        }

        return true;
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
}