// Ignore Spelling: Boid Boids Colour

using System;
using UnityEngine;

public class Boid : MonoBehaviour
{
    public Color BoidColour
    {  get; private set; }

    private void Awake()
    {
        BoidColour = new Color(UnityEngine.Random.Range(0.0f, 1.0f), UnityEngine.Random.Range(0.0f, 1.0f), UnityEngine.Random.Range(0.0f, 1.0f));
    }

    void Update()
    {
        Boid[] adjacentBoids = GetAdjacentBoids();

        foreach (Boid adjacentBoid in adjacentBoids)
        {
            Debug.DrawLine(this.transform.position, adjacentBoid.transform.position, BoidColour);
        }
    }

    void OnDrawGizmos()
    {
        if (BoidManager.Instance != null)
        {
            Gizmos.DrawWireSphere(transform.position, BoidManager.Instance.BoidRadiusOfInteraction);
        }
    }

    Boid[] GetAdjacentBoids()
    {
        return Array.FindAll(BoidManager.Instance.AllBoids, ValidateBoidForInteraction);
    }

    bool ValidateBoidForInteraction(Boid boid)
    {
        if (boid == this)
        {
            return false;
        }

        Vector3 directionToBoid = boid.transform.position - this.transform.position;
        Vector3 normalisedDirection = Vector3.Normalize(directionToBoid);
        float distanceToBoid = directionToBoid.magnitude;

        if (distanceToBoid > BoidManager.Instance.BoidRadiusOfInteraction)
        {
            return false;
        }

        if (!IsInVisionCone(boid, normalisedDirection))
        {
            return false;
        }

        return true;
    }

    bool IsInVisionCone(Boid boid, Vector3 normalisedDirectionToBoid)
    {
        float dotProduct = Vector3.Dot(this.transform.forward, normalisedDirectionToBoid);
        return dotProduct > BoidManager.Instance.LineOfSightDotProduct;
    }
}