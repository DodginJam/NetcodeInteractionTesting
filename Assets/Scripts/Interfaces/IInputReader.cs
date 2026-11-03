using UnityEngine;

public interface IInputReader
{
    public bool GetInteractionTapped();

    public void ResetInteractionFlag();

    public Vector2 GetMovementValues();

    public bool GetIsSprintPressed();
}
