using UnityEngine;

public interface IState
{
    public void OnEnter(CharacterStateController stateController);

    public void OnExit(CharacterStateController stateController);

    public void OnUpdate(CharacterStateController stateController);
}
