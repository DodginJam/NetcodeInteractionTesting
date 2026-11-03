using UnityEngine;

public class NoAction : ActionState
{
    public override void OnEnter(CharacterStateController stateController)
    {

    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        if (stateController.Input.GetInteractionTapped() == true)
        {
            stateController.Input.ResetInteractionFlag();
            stateController.ActionStates.SwitchState(ActionStateManager.State.TryInteracting, stateController);
        }
    }
}
