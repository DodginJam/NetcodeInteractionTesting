public abstract class BaseState : IState
{
    public abstract void OnEnter(BaseStateController stateController);

    public abstract void OnExit(BaseStateController stateController);

    public abstract void OnUpdate(BaseStateController stateController);
}
