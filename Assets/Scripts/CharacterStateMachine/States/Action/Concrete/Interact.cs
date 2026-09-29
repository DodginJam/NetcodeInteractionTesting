using UnityEngine;

public class Interact : ActionState
{
    public override void OnEnter(CharacterStateController stateController)
    {
        Debug.Log("Entered Interact State");
        stateController.MovementStates.SwitchState(MovementStateManager.State.Prevent, stateController);
    }

    public override void OnExit(CharacterStateController stateController)
    {
        stateController.MovementStates.SwitchState(MovementStateManager.State.Idle, stateController);
    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        if (ValidateEndOfInteractionAttempt(stateController))
        {
            stateController.ActionStates.SwitchState(ActionStateManager.State.None, stateController);
        }
    }

    public bool ValidateEndOfInteractionAttempt(CharacterStateController stateController)
    {
        if (!stateController.Input.IsInteractionAttempting)
        {
            return true;
        }

        return false;
    }
}
