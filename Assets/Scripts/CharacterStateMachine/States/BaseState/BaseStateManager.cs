using System;
using System.Collections.Generic;

public abstract class BaseStateManager<StateEnum, StateType> where StateEnum : Enum where StateType : IState
{
    /// <summary>
    /// Key-Value Pairs of the States - enum for the key, and the state as the value.
    /// </summary>
    public Dictionary<StateEnum, StateType> States
    { get; protected set; }

    /// <summary>
    /// The current state selected within the state manager.
    /// </summary>
    public StateType CurrentState
    { get; set; }

    /// <summary>
    /// Exits the current state and enters the provided new state.
    /// </summary>
    /// <param name="newState"></param>
    public void SwitchState(StateEnum newState, CharacterStateController stateController)
    {
        CurrentState?.OnExit(stateController);
        CurrentState = States[newState];
        CurrentState.OnEnter(stateController);
    }

    /// <summary>
    /// To be called ever tick the state manager is updated, calls update on the current state.
    /// </summary>
    public void UpdateCurrentState(CharacterStateController stateController)
    {
        CurrentState.OnUpdate(stateController);
    }

    public BaseStateManager()
    {
        States = new Dictionary<StateEnum, StateType>();
    }
}
