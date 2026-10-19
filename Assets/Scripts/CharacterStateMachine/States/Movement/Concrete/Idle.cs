using UnityEngine;

public class Idle : MovementState
{
    public override void OnEnter(CharacterStateController stateController)
    {

    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        // CheckQuadsForInteractableBoids for state transitions.
        if (IsMovementInputOccurring(stateController))
        {
            {
                if (stateController.Input.IsSprintPressed)
                {
                    stateController.MovementStates.SwitchState(MovementStateManager.State.Run, stateController);
                    return;
                }
                else
                {
                    stateController.MovementStates.SwitchState(MovementStateManager.State.Walk, stateController);
                    return;
                }
            }
        }
    }
}
