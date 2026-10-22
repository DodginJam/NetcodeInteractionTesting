// Ignore Spelling: Boid Boids Colour

using System.Collections.Generic;
using UnityEngine;

public class Boid : MonoBehaviour
{
    public CharacterController CharacterController
    { get; private set; }

    private Color BoidColour
    { get; set; }

    private List<Boid> AdjacentBoids
    { get; set; }

    private Collider[] AdjacentObstacles
    {  get; set; }

    private int playerLayerMask;

    private const int maxColliders = 30;


    private void Awake()
    {
        playerLayerMask = LayerMask.NameToLayer("Player");
        BoidColour = new Color(UnityEngine.Random.Range(0.0f, 1.0f), UnityEngine.Random.Range(0.0f, 1.0f), UnityEngine.Random.Range(0.0f, 1.0f));
        CharacterController = GetComponent<CharacterController>();
        AdjacentObstacles = new Collider[maxColliders];
    }

    void Update()
    {
        OnUpdate();
    }

    async void CheckForTaskRequest()
    {
        await Caller();
    }

    async Awaitable Caller()
    {
        await Awaitable.BackgroundThreadAsync();

        

        await Awaitable.MainThreadAsync();

        Debug.Log("Task Complete");
    }

    void OnUpdate()
    {
        // Get the direction for the boid to turn towards.
        Vector3 newSteeringDirection = GetSteeringDirection();

        // Handle zero steering influence by setting direction to turn be the existing direction.
        if (newSteeringDirection == Vector3.zero)
        {
            newSteeringDirection = transform.forward;
        }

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
        Vector3 overallSeperationDirection = Vector3.zero;

        Vector3 overallAlignmentDirection = Vector3.zero;

        Vector3 overallCohesionDirection = Vector3.zero;
        Vector3 averageAdjacentBoidsPosition = Vector3.zero;

        Vector3 surrondingColliderAvoidenceDirection = Vector3.zero;
        Vector3 forwardColliderAvoidenceDirection = Vector3.zero;
        Vector3 playerAvoidenceDirection = Vector3.zero;

        // All boids found within the boids interaction radius and within its cone o vision.
        FindAdjacentBoids(BoidManager.Instance.QuadTreeManager);
        foreach (Boid adjacentBoid in AdjacentBoids)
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

        if (AdjacentBoids.Count > 0)
        {
            // Get the average position of the adjacent boids.
            averageAdjacentBoidsPosition /= AdjacentBoids.Count;
            // Add the direction to the average position of adjacent boids to the cohesion direction.
            overallCohesionDirection += averageAdjacentBoidsPosition - transform.position;
        }

        // Nearby colliders detected via the Overlap Sphere get their directions from the boid calculated towards the steering influence.
        int amountFound = GetNearbyObstaclesHits();

        for (int i = 0; i < amountFound; i++)
        {
            if (AdjacentObstacles[i] == null)
            {
                break;
            }

            Vector3 pointToAvoid = AdjacentObstacles[i].ClosestPoint(transform.position);
            Vector3 directionToHit = pointToAvoid - transform.position;
            float distanceToHit = directionToHit.magnitude;

            if (AdjacentObstacles[i].gameObject.layer == playerLayerMask)
            {
                // Debug.Log("Player Layer Detected");
                float playerAvoidenceInfluence = GetClampedNormalisedDistance(distanceToHit, BoidManager.Instance.SurroundingColliderDetectionRadius);
                playerAvoidenceDirection -= playerAvoidenceInfluence * directionToHit;
            }
            else
            {
                float obstacleAvoidenceInfluence = GetClampedNormalisedDistance(distanceToHit, BoidManager.Instance.SurroundingColliderDetectionRadius);
                surrondingColliderAvoidenceDirection -= obstacleAvoidenceInfluence * directionToHit;
            }
        }

        // Nearby collider detected via the forward cast SphereCast get directions from the boid calculated towards the steering influence.
        bool forwardHitFound = GetForwardObstaclesHit(out RaycastHit hit);
        if (forwardHitFound)
        {
            Vector3 directionToHit = hit.point - transform.position;
            float distanceToHit = directionToHit.magnitude;

            float avoidenceInfluence = GetClampedNormalisedDistance(distanceToHit, BoidManager.Instance.ForwardColliderDetectionDistance);
            forwardColliderAvoidenceDirection -= avoidenceInfluence * directionToHit;
        }

        overallSeperationDirection = NormaliseSteering(overallSeperationDirection);
        overallAlignmentDirection = NormaliseSteering(overallAlignmentDirection);
        overallCohesionDirection = NormaliseSteering(overallCohesionDirection);
        surrondingColliderAvoidenceDirection = NormaliseSteering(surrondingColliderAvoidenceDirection);
        forwardColliderAvoidenceDirection = NormaliseSteering(forwardColliderAvoidenceDirection);
        playerAvoidenceDirection = NormaliseSteering(playerAvoidenceDirection);

        // The final value of steering to be returned.
        Vector3 overallSteeringDirection = (
            // Allow for the steering behaviors to have their strength adjusted via strength multiplier.
            (overallSeperationDirection * BoidManager.Instance.SeparationSteerStrength) +
            (overallAlignmentDirection * BoidManager.Instance.AlignmentSteerStrength) +
            (overallCohesionDirection * BoidManager.Instance.CohesionSteerStrength) +
            (surrondingColliderAvoidenceDirection * BoidManager.Instance.SurroundingColliderAvoidanceSteerStrength) + 
            (forwardColliderAvoidenceDirection * BoidManager.Instance.ForwardColliderAvoidanceSteerStrength) +
            (playerAvoidenceDirection * BoidManager.Instance.PlayerAvoidanceSteerStrength)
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
            Vector3 incomingDirection = hit.moveDirection;
            Vector3 bounceDirection = Vector3.Reflect(incomingDirection, hit.normal);
            bounceDirection.y = 0f;
            transform.rotation = Quaternion.LookRotation(bounceDirection);
        }
    }

    void OnDrawGizmos()
    {
        if (BoidManager.Instance != null && BoidManager.Instance.GetAllBoids()[0] == this)
        {
            // Drawing the cone of vision on the Y Axis.
            float angleFromCentre = Mathf.Acos(BoidManager.Instance.ConeOfVisionDotProduct) * Mathf.Rad2Deg;
            Vector3 direction = Quaternion.Euler(0, angleFromCentre, 0) * transform.forward;
            Gizmos.DrawRay(transform.position, direction * BoidManager.Instance.BoidRadiusOfInteraction);
            Vector3 direction2 = Quaternion.Euler(0, -angleFromCentre, 0) * transform.forward;
            Gizmos.DrawRay(transform.position, direction2 * BoidManager.Instance.BoidRadiusOfInteraction);

            // Draw Radius of Boid Sight
            Gizmos.color = Color.gold;
            Gizmos.DrawWireSphere(transform.position, BoidManager.Instance.BoidRadiusOfInteraction);

            // Draw Radius of Boid Separation
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, BoidManager.Instance.SeparationRadius);

            // Draw Radius of Obstacle Finding Surroundings
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(transform.position, BoidManager.Instance.SurroundingColliderDetectionRadius);

            // Draw Sphere Cast for forward obstacle detection.
            Gizmos.color = Color.cyan;
            Gizmos.DrawSphere(transform.position, BoidManager.Instance.ForwardCastRadius);

            Gizmos.DrawLine(transform.position, transform.position + (transform.forward * BoidManager.Instance.ForwardColliderDetectionDistance));

            Gizmos.DrawLine(transform.position + (transform.up * BoidManager.Instance.ForwardCastRadius), transform.position + (transform.up * BoidManager.Instance.ForwardCastRadius) + (transform.forward * BoidManager.Instance.ForwardColliderDetectionDistance));
            Gizmos.DrawLine(transform.position - (transform.up * BoidManager.Instance.ForwardCastRadius), transform.position - (transform.up * BoidManager.Instance.ForwardCastRadius) + (transform.forward * BoidManager.Instance.ForwardColliderDetectionDistance));

            Gizmos.DrawLine(transform.position + (transform.right * BoidManager.Instance.ForwardCastRadius), transform.position + (transform.right * BoidManager.Instance.ForwardCastRadius) + (transform.forward * BoidManager.Instance.ForwardColliderDetectionDistance));
            Gizmos.DrawLine(transform.position - (transform.right * BoidManager.Instance.ForwardCastRadius), transform.position - (transform.right * BoidManager.Instance.ForwardCastRadius) + (transform.forward * BoidManager.Instance.ForwardColliderDetectionDistance));

            Gizmos.DrawSphere(transform.position + (transform.forward * BoidManager.Instance.ForwardColliderDetectionDistance), BoidManager.Instance.ForwardCastRadius);
        }


    }

    void FindAdjacentBoids()
    {
        // Handle clearing and null checking the adjacent boids list before finding boids.
        if (AdjacentBoids == null)
        {
            AdjacentBoids = new List<Boid>();
        }

        if (AdjacentBoids.Count > 0)
        {
            AdjacentBoids.Clear();
        }

        AdjacentBoids.Clear();
        AdjacentBoids = BoidManager.Instance.GetAllBoids().FindAll(ValidateBoidForInteraction);
    }

    void FindAdjacentBoids(QuadTreeManager manager)
    {
        // Handle clearing and null checking the adjacent boids list before finding boids.
        if (AdjacentBoids == null)
        {
            AdjacentBoids = new List<Boid>();
        }

        if (AdjacentBoids.Count > 0)
        {
            AdjacentBoids.Clear();
        }

        manager.RootQuad.CheckQuadsForInteractableBoids(this, AdjacentBoids);
        AdjacentBoids.RemoveAll(boid => !ValidateBoidForInteraction(boid));
    }

    int GetNearbyObstaclesHits()
    {
        int obstaclesFound = Physics.OverlapSphereNonAlloc(
            transform.position,
            BoidManager.Instance.SurroundingColliderDetectionRadius,
            AdjacentObstacles,
            BoidManager.Instance.LayersToAvoidCollision
            );

        return obstaclesFound;
    }

    bool GetForwardObstaclesHit(out RaycastHit hit)
    {
        bool foundHit = Physics.SphereCast(
            transform.position,
            BoidManager.Instance.ForwardCastRadius,
            transform.forward,
            out hit,
            BoidManager.Instance.ForwardColliderDetectionDistance,
            BoidManager.Instance.LayersToAvoidCollision
            );

        return foundHit;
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