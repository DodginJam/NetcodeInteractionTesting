// Ignore Spelling: Initialise

using UnityEngine;

public abstract class BaseStateController : MonoBehaviour
{
    [field: SerializeField]
    public CharacterValues Values
    { get; private set; }

    protected abstract void InitialiseStates();

    protected abstract void InitialiseController();
}