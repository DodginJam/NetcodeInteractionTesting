using Unity.AI.Navigation.LowLevel;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour, InputSystem_Actions.IPlayerActions
{
    private InputSystem_Actions InputSystemActions;                  
    private InputSystem_Actions.PlayerActions PlayerActions;   

    public Vector2 MovementValues
    {  get; private set; }

    public Vector2 LookValues
    { get; private set; }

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Debug.Log($"MovementValues: {MovementValues[0]}, {MovementValues[1]}");
        Debug.Log($"LookValues: {LookValues[0]}, {LookValues[1]}");
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.started || context.canceled)
        {
            Vector2 value = context.ReadValue<Vector2>();

            MovementValues = new Vector2(value[0], value[1]);
        }
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        if (context.started || context.canceled)
        {
            Vector2 value = context.ReadValue<Vector2>();

            LookValues = new Vector2(value[0], value[1]);
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {

    }

    public void OnInteract(InputAction.CallbackContext context)
    {

    }
    public void OnCrouch(InputAction.CallbackContext context)
    {

    }

    public void OnJump(InputAction.CallbackContext context)
    {

    }

    public void OnSprint(InputAction.CallbackContext context)
    {

    }

    public void OnPrevious(InputAction.CallbackContext context)
    {

    }

    public void OnNext(InputAction.CallbackContext context)
    {

    }
}
