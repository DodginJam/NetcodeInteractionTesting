using UnityEngine;

public class TryInteracting : ActionState
{
    public override void OnEnter(CharacterStateController stateController)
    {
        // Debug.Log("ActionState: Entered TryInteracting State");
        // stateController.MovementStates.SwitchState(MovementStateManager.State.Prevent, stateController);
    }

    public override void OnExit(CharacterStateController stateController)
    {
        
    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        if (stateController.Interaction.TryInteract(out IInteractive interactiveFound))
        {
            interactiveFound.OnInteract(stateController.Interaction);
        }

        stateController.ActionStates.SwitchState(ActionStateManager.State.NoAction, stateController);

        // stateController.MovementStates.SwitchState(MovementStateManager.State.Idle, stateController);
    }
}
