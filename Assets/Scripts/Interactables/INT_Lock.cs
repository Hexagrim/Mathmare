using System;
using Unity.VisualScripting;
using UnityEngine;

public class INT_Lock : Interactables
{
    public bool locked = true;
    public Interactables connectedInt;

    public Outline Ol,Ol1;

    protected override void Start()
    {

        base.Start();
        locked = true;

        Ol.enabled = false;
        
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
        Ol.enabled = true;

    }

    public override void StopLooking()
    {
        base.StopLooking();

        Ol.enabled = false;
    }

    void Unlock()
    {
        locked = false;
        connectedInt.canUse = true;
        Ol.enabled = false;
        
    }

    public override void Use()
    {
        base.Use();
    }
    private void Update()
    {
        Ol1.enabled = Ol.isActiveAndEnabled;
    }

}
