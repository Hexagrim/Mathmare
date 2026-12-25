using UnityEngine;

public class Interactables : MonoBehaviour
{
    protected bool Using;
    public bool canUse = true;
    public Item requiredItem;
    protected PickItemScript pickItem;
    //fun :>
    protected virtual void Start()
    {
       pickItem = FindAnyObjectByType<PickItemScript>();
        canUse = true;
    }

    public virtual void Look()
    {

    }

    public virtual void StopLooking()
    {

    }

    public virtual void Use()
    {
        if (requiredItem != null && canUse)
        {


            if (requiredItem == pickItem.heldItem)
            {
                OnUse();
            }
        }
        else if(canUse)
        {
            OnUse();
        }
        else
        {
            //cannot use this interactable stuff ---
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