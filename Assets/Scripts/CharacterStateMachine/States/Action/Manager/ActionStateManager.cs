// Ignore Spelling: Initialise

public class ActionStateManager : BaseStateManager<ActionStateManager.State, ActionState>
{
    public enum State
    {
        NoAction,
        TryInteracting,
        Carry,
        Loaded
    }

    public ActionStateManager() : base()
    {
        States.Add(State.NoAction, new NoAction());
        States.Add(State.TryInteracting, new TryInteracting());
        States.Add(State.Carry, new Carry());
        States.Add(State.Loaded, new Loaded());
    }
}
