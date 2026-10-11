// Ignore Spelling: Boid Boids Colour

using System;
using UnityEngine;

public class Boid : MonoBehaviour
{
    public Color BoidColour
    {  get; private set; }

    public CharacterController CharacterController
    {  get; private set; }

    private void Awake()
    {
        BoidColour = new Color(UnityEngine.Random.Range(0.0f, 1.0f), UnityEngine.Random.Range(0.0f, 1.0f), UnityEngine.Random.Range(0.0f, 1.0f));
        CharacterController = GetComponent<CharacterController>();

        // transform.rotation = Quaternion.Euler(0,UnityEngine.Random.Range(0.0f, 360.0f),0);
    }

    void Update()
    {
        Boid[] adjacentBoids = GetAdjacentBoids();
        Vector3 overallSteeringDirection = Vector3.zero;

        foreach (Boid adjacentBoid in adjacentBoids)
        {
            Vector3 directionToBoid = adjacentBoid.transform.position - transform.position;
            float distanceToBoid = directionToBoid.magnitude;

            float steerInfluence = GetSteeringInfluence(distanceToBoid);
            // The steering influence ratio is multiplied by the direction to the boid for the direction to turn - this is subtracted from the overall steering direction to attempt to steer away. 
            overallSteeringDirection -= steerInfluence * directionToBoid;
        }

        // Prevent upwards / downwards turning.
        overallSteeringDirection.y = 0;
        // Further more, forward direction is added to ensure forward steering.
        overallSteeringDirection += Vector3.ProjectOnPlane(transform.forward, Vector3.up);
        // Steering normalised to flatten the additive steering values from all nearby boids. 
        overallSteeringDirection.Normalize();

        // Get the new direction to rotate towards from the overall steering vector.
        Quaternion newDirection = Quaternion.LookRotation(overallSteeringDirection);
        // Rotate the boids from its current rotation towards the new rotation based on the allowed rotation speed. 
        CharacterController.transform.rotation = Quaternion.RotateTowards(CharacterController.transform.rotation, newDirection, BoidManager.Instance.RotationSpeed * Time.deltaTime);

        CharacterController.Move(BoidManager.Instance.ForwardMovementSpeed * Time.deltaTime * transform.forward);
    }

    /// <summary>
    /// Get a value from 0 to 1 representing strength of influence the boid should have on this boids steering.
    /// </summary>
    /// <param name="distanceToBoid"></param>
    /// <returns></returns>
    float GetSteeringInfluence(float distanceToBoid)
    {
        return 1f - Mathf.Clamp01(distanceToBoid / BoidManager.Instance.SeparationRadius);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.transform.gameObject.layer == 9)
        {
            Vector3 incomingDirection = hit.moveDirection;
            Vector3 bounceDirection = Vector3.Reflect(incomingDirection, hit.normal);
            bounceDirection.y = 0f;
            transform.rotation = Quaternion.LookRotation(bounceDirection);
        }
        else if (hit.transform.gameObject.layer == 10)
        {
            Debug.Log("Boid Collision");
        }
    }

    void OnDrawGizmos()
    {
        if (BoidManager.Instance != null)
        {
/*
            float angleFromCentre = Mathf.Acos(BoidManager.Instance.LineOfSightDotProduct) * Mathf.Rad2Deg;

            Vector3 direction = Quaternion.Euler(0, angleFromCentre, 0) * transform.forward;

            Gizmos.DrawRay(transform.position, direction * BoidManager.Instance.BoidRadiusOfInteraction);

            Vector3 direction2 = Quaternion.Euler(0, -angleFromCentre, 0) * transform.forward;

            Gizmos.DrawRay(transform.position, direction2 * BoidManager.Instance.BoidRadiusOfInteraction);

            // Draw Radius of Boid Sight
            Gizmos.DrawWireSphere(transform.position, BoidManager.Instance.BoidRadiusOfInteraction);

            // Draw Radius of Boid Separation
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, BoidManager.Instance.SeparationRadius);
*/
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