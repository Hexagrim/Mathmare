using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Outline))]
public abstract class Item : MonoBehaviour
{
    
    public int itemId;

    public virtual void PickUp()
    {
        GetComponent<Rigidbody>().isKinematic = true;
        //GetComponent<ItemSway>().enabled = true;
    }
    
    public virtual void Drop()
    {
        GetComponent<Rigidbody>().isKinematic = false;
        GetComponent<Rigidbody>().AddTorque(Random.insideUnitSphere * 0.1f, ForceMode.Impulse);
        //GetComponent<ItemSway>().enabled = false;
    }

    protected virtual void Update()
    {
        //this run for all items while using the method with any item need to use override void :> (btw first time OOP-ing a game thing)
        
    }
    protected virtual void Start()
    {
        //same here
        GetComponent<Outline>().enabled = false;
        //Debug.Log(name + ":" + itemId);

    }
    public virtual void Use()
    {

    }
}
