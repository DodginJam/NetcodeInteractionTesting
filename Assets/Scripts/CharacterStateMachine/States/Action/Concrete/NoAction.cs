using UnityEngine;

public class NoAction : ActionState
{
    public override void OnEnter(BaseStateController stateController)
    {

    }

    public override void OnExit(BaseStateController stateController)
    {

    }

    public override void OnUpdate(BaseStateController stateController)
    {
        if (stateController.Input.GetInteractionTapped() == true)
        {
            stateController.Input.ResetInteractionFlag();
            stateController.ActionStates.SwitchState(ActionStateManager.State.TryInteracting, stateController);
        }
    }
}
