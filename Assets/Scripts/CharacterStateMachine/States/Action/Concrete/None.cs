using UnityEngine;

public class None : ActionState
{
    public override void OnEnter(CharacterStateController stateController)
    {
        Debug.Log("Entered None State");
    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        if (ValidateInteractionAttempt(stateController))
        {
            stateController.ActionStates.SwitchState(ActionStateManager.State.Interacting, stateController);
        }
    }

    public bool ValidateInteractionAttempt(CharacterStateController stateController)
    {
        if (stateController.Input.IsInteractionAttempting)
        {
            return true;
        }

        return false;
    }
}
