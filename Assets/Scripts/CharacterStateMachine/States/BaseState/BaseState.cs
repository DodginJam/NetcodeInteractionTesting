public abstract class BaseState : IState
{
    public abstract void OnEnter(CharacterStateController stateController);

    public abstract void OnExit(CharacterStateController stateController);

    public abstract void OnUpdate(CharacterStateController stateController);
}
