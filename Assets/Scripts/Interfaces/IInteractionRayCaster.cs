using System.Collections.Generic;
using UnityEngine;

public interface IInteractionRayCaster
{
    public int Priority
    { get; set; }

    public void FindInteractiveObjects(LayerMask layersToCheck, List<RayCastObjectFound> resultingList);
}
