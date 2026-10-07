using UnityEngine;

public struct RayCastObjectFound
{
    public int Priority
    { get; private set; }

    public RaycastHit HitInformation
    { get; private set; }

    public IInteractive Interactive
    { get; private set; }

    public RayCastObjectFound(int priority, RaycastHit hitInformation, IInteractive interactive)
    {
        Priority = priority;
        HitInformation = hitInformation;
        Interactive = interactive;
    }
}
