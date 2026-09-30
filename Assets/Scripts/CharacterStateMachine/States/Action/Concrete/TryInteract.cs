using UnityEngine;

public class TryInteract : ActionState
{
    public override void OnEnter(CharacterStateController stateController)
    {
        Debug.Log("ActionState: Entered TryInteract State");
        stateController.MovementStates.SwitchState(MovementStateManager.State.Prevent, stateController);
    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        if (stateController.Input.TapInteract == true)
        {
            stateController.Input.TapInteract = false;
            stateController.ActionStates.SwitchState(ActionStateManager.State.Carry, stateController);
        }
        else if (stateController.Input.HoldInteract == true)
        {
            stateController.Input.HoldInteract = false;
            stateController.ActionStates.SwitchState(ActionStateManager.State.Loaded, stateController);
        }
    }
}
