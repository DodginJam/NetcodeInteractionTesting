using UnityEngine;

public class Run : MovementState
{
    public override void OnEnter(BaseStateController stateController)
    {

    }

    public override void OnExit(BaseStateController stateController)
    {

    }

    public override void OnUpdate(BaseStateController stateController)
    {
        // Check for state transitions.
        if (IsMovementInputOccurring(stateController))
        {
            if (!stateController.Input.GetIsSprintPressed())
            {
                stateController.MovementStates.SwitchState(MovementStateManager.State.Walk, stateController);
                return;
            }
        }
        else
        {
            stateController.MovementStates.SwitchState(MovementStateManager.State.Idle, stateController);
            return;
        }

        // Move the character to a running speed.
        MoveCharacter(stateController.Values.RunSpeed, stateController, out Vector3 movementVector, true);

        RotateCharacter(movementVector, stateController);
    }
}
