using UnityEngine;

public interface IState
{
    public void OnEnter(BaseStateController stateController);

    public void OnExit(BaseStateController stateController);

    public void OnUpdate(BaseStateController stateController);
}
