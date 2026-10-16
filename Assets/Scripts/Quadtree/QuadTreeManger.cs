// Ignore Spelling: Boid Boids

using UnityEngine;
using System.Collections.Generic;

public class QuadTreeManger : MonoBehaviour
{
    [field: SerializeField, Min(1)]
    public float RootLength
    { get; private set; } = 100f;

    public BoidManager BoidManager
    { get; private set; }

    [field: SerializeField, Min(1)]
    public int MinObjectsForDivision
    { get; private set; } = 4;

    public Quad RootQuad
    { get; private set; }

    private void Awake()
    {
        BoidManager = FindAnyObjectByType<BoidManager>();

        RootQuad = new Quad(transform.position, RootLength);
    }

    // Update is called once per frame
    void Update()
    {
        bool answer = RootQuad.IsPositionInConfines(BoidManager.AllBoids[0].transform.position);
        Debug.Log($"The boid is in bounds: {answer}");
    }

    private void OnDrawGizmos()
    {
        RootQuad.DrawQuad();
    }
}

public struct Quad
{
    public Vector3 WorldCenterPosition
    { get; private set; }

    public float Length
    { get; private set; }

    public float Extents
    { get; private set; }

    public Quad[] SubQuads
    { get; private set; }

    public int NumberOfEntitiesWithin
    { get; private set; }

    public List<Boid> ObjectsWithin
    { get; private set; }

    public bool IsPositionInConfines(Vector3 positionToCheck)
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

    public Quad(Vector3 worldPosition, float length)
    {
        WorldCenterPosition = new Vector3(worldPosition.x, 0, worldPosition.z);
        Length = length;
        Extents = Length / 2f;
        SubQuads = null;
        NumberOfEntitiesWithin = 0;
        ObjectsWithin = new List<Boid>();
    }

    public void DrawQuad()
    {
        Gizmos.DrawWireCube(WorldCenterPosition, new Vector3(Length, 0, Length));
        Gizmos.DrawLine(WorldCenterPosition, WorldCenterPosition + new Vector3(Extents, 0, Extents));
    }
}