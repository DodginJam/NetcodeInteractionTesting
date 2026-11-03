// Ignore Spelling: Initialise

using UnityEngine;

public class CharacterStateController : BaseStateController
{
    public InteractionController Interaction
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
        base.InitialiseController();
        Interaction = Utilities.FindComponentDebug<InteractionController>(this);
    }
}
