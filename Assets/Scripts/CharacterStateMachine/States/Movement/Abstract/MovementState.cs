using UnityEngine;

public abstract class MovementState : BaseState
{
    protected bool IsMovementInputOccurring(CharacterStateController stateController)
    {
        float verticalMovementValues = stateController.Input.MovementValues[0];
        float horizontalMovementValues = stateController.Input.MovementValues[1];

        return verticalMovementValues > 0 || verticalMovementValues < 0 || horizontalMovementValues > 0 || horizontalMovementValues < 0;
    }

    /// <summary>
    /// Move the character controller at a provided speed - input is normalised.
    /// </summary>
    /// <param name="movementSpeedValue"></param>
    /// <param name="stateController"></param>
    /// <param name="movementVector"></param>
    protected virtual void MoveCharacter(float movementSpeedValue, CharacterStateController stateController, out Vector3 movementVector)
    {
        movementVector = new Vector3(stateController.Input.MovementValues[0], 0, stateController.Input.MovementValues[1]).normalized;
        // Debug.Log($"Movement Vector: {movementVector[0]},{movementVector[1]}, {movementVector[2]}");

        stateController.Controller.Move(Time.deltaTime * movementSpeedValue * movementVector);
    }

    /// <summary>
    /// Rotate the characters transform to allow forward facing direction to match the movement vector.
    /// </summary>
    /// <param name="movementVector"></param>
    /// <param name="stateController"></param>
    protected virtual void RotateCharacter(Vector3 movementVector, CharacterStateController stateController)
    {
        Quaternion targetRotation = Quaternion.LookRotation(movementVector);

        stateController.Controller.transform.rotation = Quaternion.RotateTowards(stateController.transform.rotation, targetRotation, stateController.Values.RotationSpeed * Time.deltaTime);
    }
}
