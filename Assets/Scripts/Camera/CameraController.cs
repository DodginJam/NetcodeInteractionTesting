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

    private Vector3 BasePositionOffset_Min
    { get; set; }

    private Vector3 BasePositionOffset_Max
    { get; set; }

    [field: SerializeField, Header("Positional Offsets - Zoom")]
    public float MinDistance
    { get; private set; }

    [field: SerializeField]
    public float MaxDistance
    { get; private set; }

    [field: SerializeField, Range(0, 1)]
    public float ZoomLevel
    { get; private set; } = 0.5f;

    [field: SerializeField, Header("Positional Offsets - Look Ahead")]
    public float MaxLookAheadDistance
    { get; private set; } = 5.0f;

    [field: SerializeField, Header("Movement Values")]
    public float BaseMoveSpeed
    { get; private set; } = 1.0f;

    [field: SerializeField]
    public float MaxRateOfAcceleration
    { get; private set; }

    private float TimeMoving
    { get; set; }

    [field: SerializeField, Header("Rotation Values")]
    public float RotationSpeed
    { get; private set; } = 1.0f;

    [field: SerializeField, Header("External References")]
    public PlayerInputReader PlayerInputReader
    { get; private set; }

    private Vector3 CharacterControllerCentre
    { get; set; }

    private void Awake()
    {
        CharacterControllerCentre = GetCharacterControllerCenter();

        transform.LookAt(CharacterControllerCentre);
        transform.position = GetFuturePosition(Vector3.zero, 0, BasePositionOffset);

        Vector3 direction = (CharacterControllerCentre - transform.position).normalized;

        BasePositionOffset_Min = CharacterControllerCentre - direction * MinDistance;
        BasePositionOffset_Max = CharacterControllerCentre - direction * MaxDistance;

        OnCameraScroll(0);
    }

    private void OnEnable()
    {
        PlayerInputReader.OnCameraScroll += OnCameraScroll;
    }

    private void OnDisable()
    {
        PlayerInputReader.OnCameraScroll -= OnCameraScroll;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        CharacterControllerCentre = GetCharacterControllerCenter();

        CameraLookAheadMovement();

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
            Quaternion lookRotation = Quaternion.LookRotation((CharacterControllerCentre - this.transform.position).normalized);

            transform.rotation = Quaternion.RotateTowards(transform.rotation, lookRotation, RotationSpeed * Time.deltaTime);
        }
    }

    public void CameraLookAheadMovement()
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

    void OnCameraScroll(int zoomInput)
    {
        float incrementValue = 0.1f;

        ZoomLevel = Mathf.Clamp(ZoomLevel + (zoomInput * incrementValue), 0, 1);

        Vector3 lerpedPosition = Vector3.Lerp(BasePositionOffset_Min, BasePositionOffset_Max, ZoomLevel);

        BasePositionOffset = new Vector3(0, lerpedPosition.y, lerpedPosition.z);
    }

    public Vector3 GetFuturePosition(Vector3 directionToLookAhead, float distanceToLookAhead, Vector3 basePositionOffset)
    {
        return CharacterControllerCentre + (directionToLookAhead * distanceToLookAhead) + basePositionOffset;
    }

    public Vector3 GetCharacterControllerCenter()
    {
        return CharacterToFollow.transform.position + (Vector3.up * (CharacterToFollow.height / 2));
    }
}
