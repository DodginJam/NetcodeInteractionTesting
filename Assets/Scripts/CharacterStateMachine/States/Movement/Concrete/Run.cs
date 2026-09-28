using UnityEngine;

public class Run : MovementState
{
    public override void OnEnter(CharacterStateController stateController)
    {

    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        float movementValues = stateController.Input.MovementValues[0] + stateController.Input.MovementValues[1];
        bool isMovementInputOccuring = movementValues > 0 || movementValues < 0;

        // Check for state transitions.
        if (isMovementInputOccuring)
        {
            if (!stateController.Input.IsSprintPressed)
            {
                stateController.MovementStates.SwitchState(MovementStateManager.State.Walk, stateController);
            }
        }
        else
        {
            stateController.MovementStates.SwitchState(MovementStateManager.State.Idle, stateController);
        }

        // Move the character to a running speed.
        Vector3 movementVector = new Vector3(stateController.Input.MovementValues[0], 0, stateController.Input.MovementValues[1]);
        stateController.Controller.Move(movementVector * Time.deltaTime);
    }
}
