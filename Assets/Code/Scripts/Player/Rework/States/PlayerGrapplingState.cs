using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class PlayerGrapplingState : PlayerBaseState
{
    Vector3 grapplePoint;
    public override void EnterState(PlayerStateManager stateManager)
    {
        grapplePoint = stateManager.grapplePoint;
        stateManager.weapon.DestroyGrappleBullet();

        if(grapplePoint != Vector3.zero)
            stateManager.rb.useGravity = false;
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        //------CHECK FOR TRANSTITIONS------
        if(stateManager.inputHandler.CheckJump())   
        {
            stateManager.superJump();
            stateManager.SwitchState(stateManager.airborneState);
        }

        if ((Vector3.Distance(stateManager.transform.position, grapplePoint) < 1.2f))
        {
            stateManager.SwitchState(stateManager.airborneState);
        }
    }
    public override void FixedUpdateState(PlayerStateManager stateManager)
    {
        Vector3 direction = (grapplePoint - stateManager.transform.position).normalized;
        stateManager.rb.linearVelocity = direction * 25f;
    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        stateManager.rb.useGravity = true;
        stateManager.canGrapple = false;
    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {

    }
}
