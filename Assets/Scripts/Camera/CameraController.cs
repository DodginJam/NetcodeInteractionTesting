// Ignore Spelling: Lerp

using UnityEngine;

public class CameraController : MonoBehaviour
{
    [field: SerializeField]
    public CharacterController CharacterToFollow
    { get; private set; }

    [field: SerializeField]
    public Vector3 BasePositionOffset
    { get; private set; }

    [field: SerializeField]
    public float MaxLookAheadDistance
    { get; private set; } = 5.0f;

    [field: SerializeField]
    public float BaseMoveSpeed
    { get; private set; } = 1.0f;

    [field: SerializeField]
    public float MaxRateOfAcceleration
    { get; private set; }

    private float TimeMoving
    { get; set; }

    [field: SerializeField]
    public float RotationSpeed
    { get; private set; } = 1.0f;


    private void Awake()
    {
        transform.LookAt(CharacterToFollow.transform);
        transform.position = GetFuturePosition(Vector3.zero, 0, BasePositionOffset);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        CameraMovement();

        CameraRotation();
    }

    public void CameraRotation()
    {
        if (CharacterToFollow.velocity != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(GetFuturePosition(CharacterToFollow.velocity.normalized, MaxLookAheadDistance, Vector3.zero) - this.transform.position).normalized;

            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, RotationSpeed * Time.deltaTime);
        }
        else
        {
            Quaternion lookRotation = Quaternion.LookRotation((CharacterToFollow.transform.position - this.transform.position).normalized);

            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, RotationSpeed * Time.deltaTime);
        }
    }

    public void CameraMovement()
    {
        Vector3 startPosition = transform.position;
        Vector3 endposition;
        float moveSpeed;

        if (CharacterToFollow.velocity != Vector3.zero)
        {
            TimeMoving += Time.deltaTime;
            float rateOfAcceleration = Mathf.Clamp(TimeMoving * MaxRateOfAcceleration, 0, MaxRateOfAcceleration);
            // Debug.Log(rateOfAcceleration);

            float lookDistance = Mathf.Clamp(TimeMoving * MaxLookAheadDistance, 0, MaxLookAheadDistance);
            // Debug.Log(lookDistance);

            endposition = GetFuturePosition(CharacterToFollow.velocity.normalized, lookDistance, BasePositionOffset);
            moveSpeed = BaseMoveSpeed * CharacterToFollow.velocity.magnitude * rateOfAcceleration;
            transform.position = Vector3.Lerp(startPosition, endposition, Time.deltaTime * moveSpeed);
        }
        else
        {
            TimeMoving = 0;

            endposition = GetFuturePosition(Vector3.zero, 0, BasePositionOffset);
            moveSpeed = BaseMoveSpeed * Vector3.one.magnitude;
            transform.position = Vector3.Lerp(startPosition, endposition, Time.deltaTime * moveSpeed);
        }
    }

    public Vector3 GetFuturePosition(Vector3 directionToLookAhead, float distanceToLookAhead, Vector3 basePositionOffset)
    {
        return CharacterToFollow.transform.position + (directionToLookAhead * distanceToLookAhead) + basePositionOffset;
    }
}
