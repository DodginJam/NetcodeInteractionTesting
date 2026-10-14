// Ignore Spelling: Boid Boids Colour

using System;
using UnityEngine;
using static UnityEngine.InputSystem.OnScreen.OnScreenStick;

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
        OnUpdate();
    }

    void OnUpdate()
    {
        // Get the direction for the boid to turn towards.
        Vector3 newSteeringDirection = GetSteeringDirection();

        // Get the new rotation based on the direction to look towards.
        Quaternion newRotation = Quaternion.LookRotation(newSteeringDirection);

        // Rotate the boids from its current rotation towards the new rotation based on the allowed rotation speed. 
        CharacterController.transform.rotation = Quaternion.RotateTowards(CharacterController.transform.rotation, newRotation, BoidManager.Instance.RotationSpeed * Time.deltaTime);

        // Move the character controller forward.
        CharacterController.Move(BoidManager.Instance.ForwardMovementSpeed * Time.deltaTime * transform.forward);
    }

    /// <summary>
    /// Loop over adjacent boids to calculate the overall steering direction.
    /// </summary>
    /// <returns></returns>
    Vector3 GetSteeringDirection()
    {
        // All boids found within the boids interaction radius and within its cone o vision.
        Boid[] adjacentBoids = GetAdjacentBoids();
        Collider[] adjacentObstaclesHits = GetNearbyObstaclesHits();

        Vector3 overallSeperationDirection = Vector3.zero;
        Vector3 overallAlignmentDirection = Vector3.zero;
        Vector3 overallCohesionDirection = Vector3.zero;
        Vector3 averageAdjacentBoidsPosition = Vector3.zero;
        Vector3 overallColliderAvoidenceDirection = Vector3.zero;

        foreach (Boid adjacentBoid in adjacentBoids)
        {
            Vector3 directionToBoid = adjacentBoid.transform.position - transform.position;
            float distanceToBoid = directionToBoid.magnitude;
            Vector3 boidDirectionOfMovement = adjacentBoid.transform.forward;
            Vector3 boidPosition = adjacentBoid.transform.position;

            // The steering influence ratio is multiplied by the direction to the boid for the direction to turn - this is subtracted from the overall steering direction to attempt to steer away. 
            float seperationInfluence = GetClampedNormalisedDistance(distanceToBoid, BoidManager.Instance.SeparationRadius);
            overallSeperationDirection -= seperationInfluence * directionToBoid;

            // The alignment vector is built from the forward facing direction of the nearby boids scaled by how close to this boid.
            float allignmentInfluence = GetClampedNormalisedDistance(distanceToBoid, BoidManager.Instance.BoidRadiusOfInteraction);
            overallAlignmentDirection += allignmentInfluence * boidDirectionOfMovement;

            // The cohesion vector is built from the average position of all the boids visible to the boid.
            averageAdjacentBoidsPosition += boidPosition;
        }

        if (adjacentBoids.Length > 0)
        {
            // Get the average position of the adjacent boids.
            averageAdjacentBoidsPosition /= adjacentBoids.Length;
            // Add the direction to the average position of adjacent boids to the cohesion direction.
            overallCohesionDirection += averageAdjacentBoidsPosition - transform.position;
        }

        foreach (Collider collider in adjacentObstaclesHits)
        {
            Vector3 pointToAvoid = collider.ClosestPoint(transform.position);
            Vector3 directionToHit = pointToAvoid - transform.position;
            float distanceToHit = directionToHit.magnitude;

            if (BoidManager.Instance.AllBoids[0] == this)
            {
                Debug.DrawLine(pointToAvoid, transform.position);
            }

            float avoidenceInfluence = GetClampedNormalisedDistance(distanceToHit, BoidManager.Instance.SeparationRadius);
            overallColliderAvoidenceDirection -= avoidenceInfluence * directionToHit;
        }

        overallSeperationDirection = NormaliseSteering(overallSeperationDirection);
        overallAlignmentDirection = NormaliseSteering(overallAlignmentDirection);
        overallCohesionDirection = NormaliseSteering(overallCohesionDirection);
        overallColliderAvoidenceDirection = NormaliseSteering(overallColliderAvoidenceDirection);

        // The final value of steering to be returned.
        Vector3 overallSteeringDirection = (
            // Allow for the steering behaviors to have their strength adjusted via strength multiplier.
            (overallSeperationDirection * BoidManager.Instance.SeparationSteerStrength) +
            (overallAlignmentDirection * BoidManager.Instance.AlignmentSteerStrength) +
            (overallCohesionDirection * BoidManager.Instance.CohesionSteerStrength) +
            (overallColliderAvoidenceDirection * BoidManager.Instance.ColliderAvoidanceSteerStrength)
            ).normalized;

        return overallSteeringDirection;
    }

    /// <summary>
    /// Get a value from 0 to 1 representing strength of influence the boid should have on this boids steering.
    /// </summary>
    /// <param name="distanceToBoid"></param>
    /// <returns></returns>
    float GetClampedNormalisedDistance(float distanceToBoid, float distanceToCompare)
    {
        return 1f - Mathf.Clamp01(distanceToBoid / distanceToCompare);
    }

    Vector3 NormaliseSteering(Vector3 direction)
    {
        // Prevent upwards / downwards turning.
        direction.y = 0;
        // Further more, forward direction is added to ensure forward steering.
        direction += Vector3.ProjectOnPlane(transform.forward, Vector3.up);
        // Steering normalised to flatten the additive steering values from all nearby boids. 
        direction.Normalize();

        return direction;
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
        if (BoidManager.Instance != null && BoidManager.Instance.AllBoids[0] == this)
        {

            float angleFromCentre = Mathf.Acos(BoidManager.Instance.ConeOfVisionDotProduct) * Mathf.Rad2Deg;

            Vector3 direction = Quaternion.Euler(0, angleFromCentre, 0) * transform.forward;

            Gizmos.DrawRay(transform.position, direction * BoidManager.Instance.BoidRadiusOfInteraction);

            Vector3 direction2 = Quaternion.Euler(0, -angleFromCentre, 0) * transform.forward;

            Gizmos.DrawRay(transform.position, direction2 * BoidManager.Instance.BoidRadiusOfInteraction);

            // Draw Radius of Boid Sight
            Gizmos.DrawWireSphere(transform.position, BoidManager.Instance.BoidRadiusOfInteraction);

            // Draw Radius of Boid Separation
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, BoidManager.Instance.SeparationRadius);

        }
    }

    Boid[] GetAdjacentBoids()
    {
        return Array.FindAll(BoidManager.Instance.AllBoids, ValidateBoidForInteraction);
    }

    Collider[] GetNearbyObstaclesHits()
    {
        return Physics.OverlapSphere(transform.position, BoidManager.Instance.BoidRadiusOfInteraction, BoidManager.Instance.ObstacleLayers);
        //  return Physics.SphereCastAll(transform.position, BoidManager.Instance.BoidRadiusOfInteraction, Vector3.up, 0.01f, BoidManager.Instance.ObstacleLayers);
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
        return dotProduct > BoidManager.Instance.ConeOfVisionDotProduct;
    }
}