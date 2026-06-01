using System.Collections;
using UnityEngine;

public class PlayerDashingState : PlayerBaseState
{
    private float timeElapsed = 0;
    float dashDir;
    public override void EnterState(PlayerStateManager stateManager)
    {
        //--SOUNDS--
        stateManager.animator.applyRootMotion = false;
        stateManager.playerAudio.PlayDash();
        stateManager.animator.SetInteger("Index", 3);
        timeElapsed = 0f;
        if (stateManager.inputHandler.CheckMove() != 0)
        {
            dashDir = stateManager.inputHandler.CheckMove();
        }
        else
        {
            dashDir = stateManager.direction;   
        }
            stateManager.rb.linearVelocity = new Vector3(dashDir * stateManager.stats.dashSpeed, 0, 0);
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        timeElapsed += Time.deltaTime;

        if (stateManager.currentHealth <= 0)
        {
            stateManager.SwitchState(stateManager.dyingState);
            return;
        }

        if (stateManager.canGrapple && !stateManager.hookDisabled)
        {
            if (stateManager.inputHandler.CheckGrapple())
                stateManager.SwitchState(stateManager.grapplingState);
        }

        if (timeElapsed > stateManager.stats.dashTime)
        {
            if(!stateManager.GroundCheck())
            {
                stateManager.SwitchState(stateManager.airborneState);
                return;
            }
            else
            {
                if(stateManager.inputHandler.CheckMove() != 0)
                {
                    stateManager.SwitchState(stateManager.runningState);
                    return;
                }
                else
                {
                    stateManager.SwitchState(stateManager.idleState);
                    return;
                }
            }
        }
    }

    public override void FixedUpdateState(PlayerStateManager stateManager)
    {

    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        timeElapsed = 0f;
        stateManager.StartDashCD();
    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {
        Vector3 direction = new Vector3(stateManager.direction, 0f, 0f);
        foreach(ContactPoint contact in other.contacts)
        {
            if(Vector3.Dot(direction, contact.normal) < -0.1)
            {
                stateManager.rb.linearVelocity = new Vector3(stateManager.rb.linearVelocity.x, -20f, 0f);
            }
        }
    }

    public override void OnTriggerEnter(PlayerStateManager stateManager, Collider other)
    {

    }
}
