using UnityEngine;

public class InputReader : MonoBehaviour, IInputReader
{
    public Vector2 MovementValues
    { get; protected set; }

    public bool IsSprintPressed
    { get; protected set; }

    public bool IsInteractionTapped
    { get; protected set; }

    public virtual void Awake()
    {

    }

    public void ResetInteractionFlag()
    {
        IsInteractionTapped = false;
    }

    public bool GetInteractionTapped()
    {
        return IsInteractionTapped;
    }

    public Vector2 GetMovementValues()
    {
        return MovementValues;
    }

    public bool GetIsSprintPressed()
    {
        return IsSprintPressed;
    }
}
