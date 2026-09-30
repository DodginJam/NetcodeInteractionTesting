using UnityEngine;

public class NoAction : ActionState
{
    public override void OnEnter(CharacterStateController stateController)
    {
        // Debug.Log("ActionState: Entered NoAction State");
    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        if (stateController.Input.IsInteractionTapped == true)
        {
            stateController.Input.ResetInteractionFlag();
            stateController.ActionStates.SwitchState(ActionStateManager.State.TryInteracting, stateController);
        }
    }
}
