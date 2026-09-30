// Ignore Spelling: Initialise

public class ActionStateManager : BaseStateManager<ActionStateManager.State, ActionState>
{
    public enum State
    {
        None,
        TryInteracting,
        Carry,
        Loaded
    }

    public ActionStateManager() : base()
    {
        States.Add(State.None, new None());
        States.Add(State.TryInteracting, new TryInteract());
        States.Add(State.Carry, new Carry());
        States.Add(State.Loaded, new Loaded());
    }
}
