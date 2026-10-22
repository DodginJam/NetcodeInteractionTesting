// Ignore Spelling: Initialise

using UnityEngine;

public class CharacterStateController : BaseStateController
{
    public PlayerInputReader Input
    { get; private set; }

    public CharacterController Character
    { get; private set; }

    public InteractionController Interaction
    { get; private set; }

    public MovementStateManager MovementStates
    { get; private set; }

    public ActionStateManager ActionStates
    { get; private set; }

    private void Awake()
    {
        InitialiseController();

        InitialiseStates();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ActionStates.UpdateCurrentState(this);
        MovementStates.UpdateCurrentState(this);

        // Debug.Log(Character.velocity);

        // Debug.Log($"Movement State: {MovementStates.CurrentState.ToString()}");
        // Debug.Log($"Action State: {ActionStates.CurrentState.ToString()}");
    }

    protected override void InitialiseStates()
    {
        ActionStates.SwitchState(ActionStateManager.State.NoAction, this);
        MovementStates.SwitchState(MovementStateManager.State.Idle, this);
    }

    protected override void InitialiseController()
    {
        Input = Utilities.FindComponentDebug<PlayerInputReader>(this);
        Character = Utilities.FindComponentDebug<CharacterController>(this);
        Interaction = Utilities.FindComponentDebug<InteractionController>(this);
        MovementStates = new MovementStateManager();
        ActionStates = new ActionStateManager();
    }
}
