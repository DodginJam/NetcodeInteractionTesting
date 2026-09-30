using UnityEngine;

[CreateAssetMenu(fileName = "CharacterValues", menuName = "Scriptable Objects/CharacterValues")]
public class CharacterValues : ScriptableObject
{
    [field: SerializeField]
    public float WalkSpeed
    { get; private set; } = 1.0f;

    [field: SerializeField]
    public float RunSpeed
    { get; private set; } = 1.5f;

    [field: SerializeField]
    public float RotationSpeed
    { get; private set; } = 100f;
}
