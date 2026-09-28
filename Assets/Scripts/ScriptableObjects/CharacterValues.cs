using UnityEngine;

[CreateAssetMenu(fileName = "CharacterValues", menuName = "Scriptable Objects/CharacterValues")]
public class CharacterValues : ScriptableObject
{
    [field: SerializeField]
    public float WalkSpeed
    { get; private set; } = 1.0f;
}
