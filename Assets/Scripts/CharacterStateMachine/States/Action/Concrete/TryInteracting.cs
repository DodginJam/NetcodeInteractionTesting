using UnityEngine;

public class TryInteracting : ActionState
{
    public override void OnEnter(CharacterStateController stateController)
    {


    }

    public override void OnExit(CharacterStateController stateController)
    {
        
    }

    public override void OnUpdate(CharacterStateController stateController)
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
