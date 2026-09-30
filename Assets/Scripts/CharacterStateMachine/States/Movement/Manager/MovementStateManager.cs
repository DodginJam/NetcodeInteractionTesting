// Ignore Spelling: Initialise

public class MovementStateManager : BaseStateManager<MovementStateManager.State, MovementState>
{
    public enum State
    {
        Idle,
        IdleLoaded,
        Walk,
        WalkLoaded,
        Run,
        Prevent
    }

    public MovementStateManager() : base()
    {
        States.Add(State.Idle, new Idle());
        States.Add(State.IdleLoaded, new IdleLoaded());
        States.Add(State.Walk, new Walk());
        States.Add(State.WalkLoaded, new WalkLoaded());
        States.Add(State.Run, new Run());
        States.Add(State.Prevent, new Prevent());
    }
}
