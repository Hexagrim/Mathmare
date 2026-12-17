using UnityEngine;

public class INT_Lock : Interactables
{
    public bool locked;
    public override void OnUse()
    {

        base.OnUse();
        if (!locked) return;
        if (pickItem.heldItem.name != requiredItem.name)
        {
            //wrong key--
            return;
        }
        //Key unlock--

        locked = false;
        
        Destroy(this, 0.1f);

    }

}
