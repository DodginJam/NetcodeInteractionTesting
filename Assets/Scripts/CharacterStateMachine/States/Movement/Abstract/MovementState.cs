using UnityEngine;

public abstract class MovementState : BaseState
{
    protected bool IsMovementInputOccurring(CharacterStateController stateController)
    {
        float verticalMovementValues = stateController.Input.MovementValues[0];
        float horizontalMovementValues = stateController.Input.MovementValues[1];

        return verticalMovementValues > 0 || verticalMovementValues < 0 || horizontalMovementValues > 0 || horizontalMovementValues < 0;
    }

    protected virtual void MoveCharacter(float movementSpeedValue, CharacterStateController stateController)
    {
        Vector3 movementVector = new Vector3(stateController.Input.MovementValues[0], 0, stateController.Input.MovementValues[1]).normalized;
        Debug.Log($"Movement Vector: {movementVector[0]},{movementVector[1]}, {movementVector[2]}");

        stateController.Controller.Move(Time.deltaTime * movementSpeedValue * movementVector);
    }
}
