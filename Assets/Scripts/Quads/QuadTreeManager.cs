// Ignore Spelling: Boid Boids

using System.Collections.Generic;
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

    private List<Quad> AllQuads
    { get; set; } = new List<Quad>();

    private List<Quad> LeafNodes
    { get; set; } = new List<Quad>();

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
        RootQuad.ProcessObjectsWithin(BoidManager.AllBoids, this, null);
    }

    public void AddToAllQuadsList(Quad quadToAdd)
    {
        AllQuads.Add(quadToAdd);
    }

    public void AddToLeafNodesList(Quad quadToAdd)
    {
        LeafNodes.Add(quadToAdd);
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