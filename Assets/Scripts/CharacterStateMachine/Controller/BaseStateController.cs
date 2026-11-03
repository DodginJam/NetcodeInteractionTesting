// Ignore Spelling: Initialise

using UnityEngine;

public abstract class BaseStateController : MonoBehaviour
{
    [field: SerializeField]
    public CharacterValues Values
    { get; private set; }

    public MovementStateManager MovementStates
    { get; private set; }

    public ActionStateManager ActionStates
    { get; private set; }

    public IInputReader Input
    { get; private set; }

    public CharacterController Character
    { get; private set; }

    public InteractionController Interaction
    { get; private set; }

    protected abstract void InitialiseStates();

    protected virtual void InitialiseController()
    {
        Input = Utilities.FindComponentDebug<IInputReader>(this);
        Character = Utilities.FindComponentDebug<CharacterController>(this);
        MovementStates = new MovementStateManager();
        ActionStates = new ActionStateManager();
        Interaction = Utilities.FindComponentDebug<InteractionController>(this);
    }
}