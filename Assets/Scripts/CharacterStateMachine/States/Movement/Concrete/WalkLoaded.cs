using UnityEngine;

public class WalkLoaded : MovementState
{
    public override void OnEnter(CharacterStateController stateController)
    {
        // Debug.Log("MovementState: Entered WalkLoaded State");
    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        // Check for state transitions.
        if (!IsMovementInputOccurring(stateController))
        {
            stateController.MovementStates.SwitchState(MovementStateManager.State.IdleLoaded, stateController);
            return;
        }

        // Move the character to a walking speed.
        MoveCharacter(stateController.Values.WalkSpeed, stateController, out Vector3 movementVector);

        RotateCharacter(movementVector, stateController);
    }
}
