using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class PlayerGrapplingState : PlayerBaseState
{
    Vector3 grapplePoint;
    int grappleDirection; //1 is right, -1 is left
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.playerAudio.PlayPullStart();

        grapplePoint = stateManager.grapplePoint;
        stateManager.weapon.DestroyGrappleBullet();

        if(grapplePoint.x < stateManager.transform.position.x)
        {
            grappleDirection = -1;
        }
        else
        {
            grappleDirection = 1;
        }

        stateManager.CheckFlip(grappleDirection);
        stateManager.animator.SetInteger("Index", 4);

        if(grapplePoint != Vector3.zero)
            stateManager.rb.useGravity = false;

        stateManager.justGrappled = true;
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        //------CHECK FOR TRANSTITIONS------

        if (stateManager.currentHealth <= 0)
        {
            stateManager.SwitchState(stateManager.dyingState);
            return;
        }
        //if (stateManager.inputHandler.CheckJump())   
        //{
        //    stateManager.SuperJump();
        //    stateManager.SwitchState(stateManager.airborneState);
        //}

        if (!stateManager.aiming)
        {
            if (stateManager.inputHandler.CheckAttack())
            {
                stateManager.SwitchState(stateManager.attackOneState);
            }
        }

        if ((Vector3.Distance(stateManager.transform.position, grapplePoint) < 2f))
        {
            stateManager.SwitchState(stateManager.airborneState);
        }

        //----STATE BEHAVIOUR----
        stateManager.CheckFlip(grappleDirection);
    }
    public override void FixedUpdateState(PlayerStateManager stateManager)
    {
        Vector3 direction = (grapplePoint - stateManager.transform.position).normalized;
        stateManager.rb.linearVelocity = direction * 25f;
    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        stateManager.playerAudio.PlayPullEnd();
        stateManager.SuperJump();
        stateManager.rb.useGravity = true;
        stateManager.canGrapple = false;
        if(stateManager.grappleRoutine != null)
        {
            stateManager.StopCoroutine(stateManager.grappleRoutine);
            stateManager.grappleRoutine = stateManager.StartCoroutine(stateManager.GrappleCR());
        }
        else
        {
            stateManager.grappleRoutine = stateManager.StartCoroutine(stateManager.GrappleCR());
        }

    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {

    }

    public override void OnTriggerEnter(PlayerStateManager stateManager, Collider other)
    {

    }
}
