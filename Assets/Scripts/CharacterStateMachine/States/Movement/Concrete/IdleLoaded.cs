using UnityEngine;

public class IdleLoaded : MovementState
{
    public override void OnEnter(CharacterStateController stateController)
    {
        // Debug.Log("MovementState: Entered IdleLoaded State");
    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        // Check for state transitions.
        if (IsMovementInputOccurring(stateController))
        {
            stateController.MovementStates.SwitchState(MovementStateManager.State.WalkLoaded, stateController);
            return;
        }
    }
}
