using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class INT_Door : Interactables
{
    Outline Outline;
    public Animator Anim;
    PlayerMovement player;

    public bool canUse;

    protected override void Start()
    {
        base.Start();
        Outline = GetComponent<Outline>();
        player = FindAnyObjectByType<PlayerMovement>();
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

    public override void OnUse()
    {
        base.OnUse();
        if (!canUse) return;
        StartCoroutine(UseCooldown());
        if (Anim.GetCurrentAnimatorStateInfo(0).IsName("DoorClose"))
        {
            Vector3 direction = (player.transform.position - transform.position).normalized;
            float dot = Vector3.Dot(transform.forward, direction);
            if(dot > 0f)
            {
                Anim.SetTrigger("OpenFront");
            }
            else
            {
                Anim.SetTrigger("OpenBack");
            }
        }
        else
        {
            Anim.SetTrigger("Close");
        }
    }

    IEnumerator UseCooldown()
    {
        canUse = false;
        yield return new WaitForSeconds(0.2f);
        canUse = true;
    }

}
