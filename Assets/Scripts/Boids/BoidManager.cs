// Ignore Spelling: Boid Boids

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BoidManager : MonoBehaviour
{
    public static BoidManager Instance
    { get; private set; }

    private List<Boid> AllBoids
    { get; set; }

    [field: SerializeField, Range(0, 20), Header("Sensors")]
    public float BoidRadiusOfInteraction
    { get; private set; } = 10;

    [field: SerializeField, Range(-1, 1)]
    public float ConeOfVisionDotProduct
    { get; private set; } = -0.75f;

    [field: SerializeField, Range(0, 20), Header("Movement")]
    public float ForwardMovementSpeed
    { get; private set; } = 15;

    [field: SerializeField, Range(0, 1000)]
    public float RotationSpeed
    { get; private set; } = 800;

    [field: SerializeField, Range(0, 20), Header("Separation")]
    public float SeparationRadius
    { get; private set; } = 5;

    [field: SerializeField, Range(0, 1)]
    public float SeparationSteerStrength
    { get; private set; } = 1.0f;

    [field: SerializeField, Range(0, 1), Header("Alignment")]
    public float AlignmentSteerStrength
    { get; private set; } = 1.0f;

    [field: SerializeField, Range(0, 1), Header("Cohesion")]
    public float CohesionSteerStrength
    { get; private set; } = 1.0f;

    [field: SerializeField, Range(0, 1), Header("Collision Avoidance")]
    public float SurroundingColliderAvoidanceSteerStrength
    { get; private set; } = 1.0f;

    [field: SerializeField, Range(0.01f, 10f)]
    public float SurroundingColliderDetectionRadius
    { get; private set; } = 5.0f;

    [field: SerializeField, Range(0, 1), Space(10f)]
    public float ForwardColliderAvoidanceSteerStrength
    { get; private set; } = 1.0f;

    [field: SerializeField, Range(0.01f, 20f)]
    public float ForwardColliderDetectionDistance
    { get; private set; } = 5.0f;

    [field: SerializeField, Range(0.1f, 2f)]
    public float ForwardCastRadius
    { get; private set; } = 1.0f;

    [field: SerializeField, Range(0, 5), Space(10f)]
    public float PlayerAvoidanceSteerStrength
    { get; private set; } = 2;

    /// <summary>
    /// The layers from which the boid will treat as objects to avoid collision with. This is separate from the boids already established separation behavior which is for boid avoiding boid behavior. 
    /// </summary>
    [field: SerializeField, Space(10f)]
    public LayerMask LayersToAvoidCollision
    { get; private set; }

    public QuadTreeManager QuadTreeManager
    { get; private set; }

    private void Awake()
    {
        if (AllBoids != null)
        {
            AllBoids = null;
        }

        Instance = this;


        AllBoids = FindObjectsByType<Boid>().ToList<Boid>();

        if (TryGetComponent<QuadTreeManager>(out QuadTreeManager quadTreeManager))
        {
            QuadTreeManager = quadTreeManager;
        }
        else
        {
            Debug.LogError("Quad Tree Manager not found on object.");
        }

    }

    public List<Boid> GetAllBoids()
    {
        return AllBoids;
    }
}
