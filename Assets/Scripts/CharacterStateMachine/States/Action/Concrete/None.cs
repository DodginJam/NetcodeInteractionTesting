using UnityEngine;

public class None : ActionState
{
    public override void OnEnter(CharacterStateController stateController)
    {
        Debug.Log("ActionState: Entered None State");
    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        if (stateController.Input.IsInteractionAttempting)
        {
            stateController.ActionStates.SwitchState(ActionStateManager.State.TryInteracting, stateController);
        }
    }
}
