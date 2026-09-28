// Ignore Spelling: Initialise

public class ActionStateManager : BaseStateManager<ActionStateManager.State, ActionState>
{
    public enum State
    {
        None,
        Interacting,
        Carrying
    }

    public ActionStateManager() : base()
    {
        States.Add(State.None, new None());
        States.Add(State.Interacting, new Interact());
        States.Add(State.Carrying, new Carry());
    }
}
