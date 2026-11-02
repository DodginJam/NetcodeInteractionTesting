using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    private InputSystem_Actions InputSystemActions;                  
    private InputSystem_Actions.PlayerActions PlayerActions;   

    public Vector2 MovementValues
    {  get; private set; }

    public Vector2 LookValues
    { get; private set; }

    public bool IsSprintPressed
    { get; private set; }

    public bool IsInteractionTapped
    { get; private set; }

    public event Action<int> OnCameraScroll;

    private void Awake()
    {
        InputSystemActions = new InputSystem_Actions();
        PlayerActions = InputSystemActions.Player;
        PlayerActions.AddCallbacks(this);
    }

    private void OnDestroy()
    {
        InputSystemActions.Dispose();
    }

    private void OnEnable()
    {
        PlayerActions.Enable();
    }

    private void OnDisable()
    {
        PlayerActions.Disable();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        Vector2 value = context.ReadValue<Vector2>();
        MovementValues = new Vector2(value[0], value[1]);
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        Vector2 value = context.ReadValue<Vector2>();
        LookValues = new Vector2(value[0], value[1]);
    }

    public void OnAttack(InputAction.CallbackContext context)
    {

    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (context.interaction is UnityEngine.InputSystem.Interactions.TapInteraction)
            {
                IsInteractionTapped = true;
            }
        }
    }

    public void OnCrouch(InputAction.CallbackContext context)
    {

    }

    public void OnJump(InputAction.CallbackContext context)
    {

    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            IsSprintPressed = true;
        }
        else if (context.canceled)
        {
            IsSprintPressed = false;
        }
    }

    public void OnCameraView(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            int valueAsInt = (int)context.ReadValue<float>();
            OnCameraScroll?.Invoke(valueAsInt);

            Perform?.Invoke();
        }
    }

    public event Action Perform;

    public void OnPrevious(InputAction.CallbackContext context)
    {

    }

    public void OnNext(InputAction.CallbackContext context)
    {

    }

    public void ResetInteractionFlag()
    {
        IsInteractionTapped = false;
    }
}
