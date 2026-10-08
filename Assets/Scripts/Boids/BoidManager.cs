// Ignore Spelling: Boid Boids

using System;
using UnityEngine;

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
