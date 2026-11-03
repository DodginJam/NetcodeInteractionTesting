using UnityEngine;

public class Carry : ActionState
{
    public override void OnEnter(BaseStateController stateController)
    {
        // Debug.Log("ActionState: Entered Carry State");
        stateController.MovementStates.SwitchState(MovementStateManager.State.Idle, stateController);
    }

    public override void OnExit(BaseStateController stateController)
    {

    }

    public override void OnUpdate(BaseStateController stateController)
    {

    }
}

public class Loaded : Carry
{
    public override void OnEnter(BaseStateController stateController)
    {
        Debug.Log("ActionState: Entered Loaded State");
        stateController.MovementStates.SwitchState(MovementStateManager.State.IdleLoaded, stateController);
    }

    public override void OnExit(BaseStateController stateController)
    {

    }

    public override void OnUpdate(BaseStateController stateController)
    {

    }
}
