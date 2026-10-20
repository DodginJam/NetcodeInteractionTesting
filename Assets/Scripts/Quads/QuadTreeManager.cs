// Ignore Spelling: Boid Boids

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class QuadTreeManager : MonoBehaviour
{
    [field: SerializeField, Min(1)]
    public float RootLength
    { get; private set; } = 100f;

    private BoidManager BoidManager
    { get; set; }

    [field: SerializeField, Min(1)]
    public int MinObjectsForDivision
    { get; private set; } = 4;

    public Quad RootQuad
    { get; private set; }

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
        RootQuad.ProcessObjectsWithin(BoidManager.GetAllBoids(), this, null);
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
        Gizmos.DrawWireCube(this.transform.position, new Vector3(RootLength, 0, RootLength));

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