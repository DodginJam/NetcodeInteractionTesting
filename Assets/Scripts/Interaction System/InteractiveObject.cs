// Ignore Spelling: Deactive

using UnityEngine;
using System;

public class InteractiveObject : MonoBehaviour, IInteractive
{
    public bool IsActivated
    { get; private set; }

    [field: SerializeField]
    public Material BaseMaterial
    {  get; private set; }

    [field: SerializeField]
    public Material SelectedMaterial
    {  get; private set; }

    public MeshRenderer Renderer
    { get; private set; }

    public event Action<IInteractive.InteractionStatus> OnActiveStatus;

    private void Awake()
    {
        Renderer = GetComponent<MeshRenderer>();
    }

    private void OnEnable()
    {
        OnActiveStatus += ChangeMaterial;
    }

    private void OnDisable()
    {
        OnActiveStatus -= ChangeMaterial;
    }

    public void Interact(InteractionController interactionController)
    {
        if (IsActivated == false)
        {
            SetAsActivated();
        }
        else if (IsActivated == true)
        {
            SetAsDeactivated();
        }
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }

    void SetAsActivated()
    {
        IsActivated = true;
        OnActiveStatus?.Invoke(IInteractive.InteractionStatus.Active);
    }

    void SetAsDeactivated()
    {
        IsActivated = false;
        OnActiveStatus?.Invoke(IInteractive.InteractionStatus.Deactive);
    }

    void ChangeMaterial(IInteractive.InteractionStatus objectSelection)
    {
        switch (objectSelection)
        {
            case IInteractive.InteractionStatus.Deactive:
                Renderer.material = BaseMaterial;
                break;
            case IInteractive.InteractionStatus.Active:
                Renderer.material = SelectedMaterial;
                break;
            default:
                break;
        }
    }
}
