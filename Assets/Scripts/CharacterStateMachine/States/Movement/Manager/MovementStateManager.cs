// Ignore Spelling: Initialise

public class MovementStateManager : BaseStateManager<MovementStateManager.State, MovementState>
{
    public enum State
    {
        Idle,
        Walk,
        Run
    }

    public MovementStateManager() : base()
    {
        States.Add(State.Idle, new Idle());
        States.Add(State.Walk, new Walk());
        States.Add(State.Run, new Run());
    }
}
