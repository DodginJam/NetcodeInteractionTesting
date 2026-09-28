public class Idle : MovementState
{
    public override void OnEnter(CharacterStateController stateController)
    {

    }

    public override void OnExit(CharacterStateController stateController)
    {

    }

    public override void OnUpdate(CharacterStateController stateController)
    {
        float verticalMovementValues = stateController.Input.MovementValues[0];
        float horizontalMovementValues = stateController.Input.MovementValues[1];

        bool isMovementInputOccuring = verticalMovementValues > 0 || verticalMovementValues < 0 || horizontalMovementValues > 0 || horizontalMovementValues < 0;

        // Check for state transitions.
        if (isMovementInputOccuring)
        {
            if (stateController.Input.IsSprintPressed)
            {
                stateController.MovementStates.SwitchState(MovementStateManager.State.Run, stateController);
                return;
            }
            else
            {
                stateController.MovementStates.SwitchState(MovementStateManager.State.Walk, stateController);
                return;
            }
        }
    }
}
