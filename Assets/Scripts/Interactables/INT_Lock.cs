using System;
using UnityEngine;

public class INT_Lock : Interactables
{
    public bool locked = true;
    public Interactables connectedInt;
    Outline Outline;

    protected override void Start()
    {

        base.Start();
        locked = true;
        Outline = GetComponent<Outline>();
        Outline.enabled = false;
        connectedInt.canUse = false;
    }
    public override void OnUse()
    {

        base.OnUse();
        if (!locked) return;
        //Key unlock--

        Unlock();
        Destroy(this, 0.1f);

    }
    public override void Look()
    {
        base.Look();
        Outline.enabled = true;
    }
    public override void StopLooking()
    {
        base.StopLooking();
        Outline.enabled = false;
    }

    void Unlock()
    {
        locked = false;
        connectedInt.canUse = true;
        Outline.enabled = false;
    }

    public override void Use()
    {
        base.Use();
    }
}
