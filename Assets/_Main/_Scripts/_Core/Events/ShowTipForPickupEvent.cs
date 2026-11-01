using UnityEngine;

public class ShowTipForPickupEvent
{
    public readonly Vector3 ObjectPosition;
    public ShowTipForPickupEvent(Vector3 objectPos)
    {
        ObjectPosition = objectPos;
    }
}