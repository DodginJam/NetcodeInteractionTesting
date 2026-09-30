using UnityEngine;

public class Walk : MovementState
{
    public override void OnEnter(CharacterStateController stateController)
    {
        // Debug.Log("MovementState: Entered Walk State");
    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        // Check for state transitions.
        if (IsMovementInputOccurring(stateController))
        {
            if (stateController.Input.IsSprintPressed)
            {
                stateController.MovementStates.SwitchState(MovementStateManager.State.Run, stateController);
                return;
            }
        }
        else
        {
            stateController.MovementStates.SwitchState(MovementStateManager.State.Idle, stateController);
            return;
        }

        // Move the character to a walking speed.
        MoveCharacter(stateController.Values.WalkSpeed, stateController, out Vector3 movementVector);

        RotateCharacter(movementVector, stateController);
    }
}
