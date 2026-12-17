using UnityEngine;

public class Interactables : MonoBehaviour
{
    protected bool Using;
    public Item requiredItem;
    protected PickItemScript pickItem;
    //fun :>
    protected virtual void Start()
    {
       pickItem = FindAnyObjectByType<PickItemScript>();
    }

    public virtual void Look()
    {

    }

    public virtual void StopLooking()
    {

    }

    public virtual void Use()
    {
        if (requiredItem == pickItem.heldItem)
        {
            OnUse();
        }
    }

    public virtual void StopUsing()
    {
        Using = false;
    }

    public virtual void OnUse()
    {
        Using = true;
    }
}