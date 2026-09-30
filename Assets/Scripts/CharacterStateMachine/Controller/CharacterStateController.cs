// Ignore Spelling: Initialise

using UnityEngine;

public class CharacterStateController : BaseStateController
{
    public PlayerInputReader Input
    { get; private set; }

    public CharacterController Controller
    { get; private set; }

    public MovementStateManager MovementStates
    { get; private set; }

    public ActionStateManager ActionStates
    { get; private set; }

    private void Awake()
    {
        Input = Utilities.FindComponentDebug<PlayerInputReader>(this);
        Controller = Utilities.FindComponentDebug<CharacterController>(this);
        MovementStates = new MovementStateManager();
        ActionStates = new ActionStateManager();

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

        // Debug.Log($"Movement State: {MovementStates.CurrentState.ToString()}");
    }

    protected override void InitialiseStates()
    {
        ActionStates.SwitchState(ActionStateManager.State.None, this);
        MovementStates.SwitchState(MovementStateManager.State.Idle, this);
    }
}
