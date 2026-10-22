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
    public float LookAheadDistance
    { get; private set; } = 5.0f;

    [field: SerializeField]
    public float BaseMoveSpeed
    { get; private set; } = 1.0f;


    private void Awake()
    {
        transform.LookAt(CharacterToFollow.transform);
        transform.position = GetFuturePosition(Vector3.zero, 0);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 startPosition = transform.position;
        Vector3 endposition;
        float moveSpeed;

        if (CharacterToFollow.velocity != Vector3.zero)
        {
            endposition = GetFuturePosition(CharacterToFollow.velocity.normalized, LookAheadDistance);
            moveSpeed = BaseMoveSpeed * CharacterToFollow.velocity.magnitude;
            transform.position = Vector3.Lerp(startPosition, endposition, Time.deltaTime * moveSpeed);
        }
        else
        {
            endposition = GetFuturePosition(Vector3.zero, 0);
            moveSpeed = BaseMoveSpeed * Vector3.one.magnitude;
            transform.position = Vector3.Lerp(startPosition, endposition, Time.deltaTime * moveSpeed);
        }

    }

    public Vector3 GetFuturePosition(Vector3 directionToLookAhead, float distanceToLookAhead)
    {
        return CharacterToFollow.transform.position + (directionToLookAhead * distanceToLookAhead) + BasePositionOffset;
    }
}
