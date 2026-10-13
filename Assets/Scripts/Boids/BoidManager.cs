// Ignore Spelling: Boid Boids

using System;
using UnityEngine;
using UnityEngine.Internal;

public class BoidManager : MonoBehaviour
{
    public static BoidManager Instance
    { get; private set; }

    public Boid[] AllBoids
    { get; set; }

    [field: SerializeField, Range(0, 20)]
    public float BoidRadiusOfInteraction
    { get; private set; }

    [field: SerializeField, Range(-1, 1)]
    public float LineOfSightDotProduct
    { get; private set; } = 0;

    [field: SerializeField, Range(0, 20)]
    public float ForwardMovementSpeed
    { get; private set; } = 0;

    [field: SerializeField, Range(0, 1000)]
    public float RotationSpeed
    { get; private set; } = 500;

    [field: SerializeField, Range(0, 20)]
    public float SeparationRadius
    {  get; private set; } = 5;

    [field: SerializeField, Range(0, 1)]
    public float SeparationSteerStrength
    { get; private set; } = 1.0f;

    [field: SerializeField, Range(0, 1)]
    public float AlignmentSteerStrength
    { get; private set; } = 1.0f;

    [field: SerializeField, Range(0, 1)]
    public float CohesionSteerStrength
    { get; private set; } = 1.0f;

    [field: SerializeField]
    public LayerMask ObstacleLayers
    {  get; private set; }

    private void Awake()
    {
        if (AllBoids != null)
        {
            AllBoids = null;
        }

        Instance = this;

        AllBoids = FindObjectsByType<Boid>();
    }
}
