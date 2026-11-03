using UnityEngine;

public class TryInteracting : ActionState
{
    public override void OnEnter(BaseStateController stateController)
    {


    }

    public override void OnExit(BaseStateController stateController)
    {
        
    }

    public override void OnUpdate(BaseStateController stateController)
    {
        if (stateController.Interaction.GetNearestInteractiveObject(out IInteractive interactiveFound))
        {
            interactiveFound.Interact(stateController.Interaction);
            Debug.Log("Interaction Found");
        }
        else
        {
            Debug.Log("No Interaction To Be Found");
        }

        stateController.ActionStates.SwitchState(ActionStateManager.State.NoAction, stateController);
    }
}
