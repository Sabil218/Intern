using UnityEngine;

public class UISlot : MonoBehaviour
{
    [Header("Slot Size")]
    public BottleSize slotSize;

    [HideInInspector]
    public bool occupied = false;

    public bool CanAccept(BottleSize bottleSize)
    {
        switch (slotSize)
        {
            case BottleSize.Small:
                return bottleSize == BottleSize.Small;

            case BottleSize.Medium:
                return bottleSize == BottleSize.Small
                    || bottleSize == BottleSize.Medium;

            case BottleSize.Large:
                return true;
        }

        return false;
    }
}