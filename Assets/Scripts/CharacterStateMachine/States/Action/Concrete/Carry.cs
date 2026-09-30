using UnityEngine;

public class Carry : ActionState
{
    public override void OnEnter(CharacterStateController stateController)
    {
        Debug.Log("ActionState: Entered Carry State");
        stateController.MovementStates.SwitchState(MovementStateManager.State.Idle, stateController);
    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        if (stateController.Input.TapInteract == true)
        {
            stateController.Input.TapInteract = false;
            stateController.ActionStates.SwitchState(ActionStateManager.State.None, stateController);
        }
    }
}

public class Loaded : Carry
{
    public override void OnEnter(CharacterStateController stateController)
    {
        Debug.Log("ActionState: Entered Loaded State");
        stateController.MovementStates.SwitchState(MovementStateManager.State.IdleLoaded, stateController);
    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        if (stateController.Input.HoldInteract == true)
        {
            stateController.Input.HoldInteract = false;
            stateController.ActionStates.SwitchState(ActionStateManager.State.None, stateController);
        }
    }
}
