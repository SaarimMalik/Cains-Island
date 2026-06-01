using DG.Tweening.Core.Easing;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class PlayerAirborneState : PlayerBaseState
{
    private float moveInput;
    public override void EnterState(PlayerStateManager stateManager)
    {
        
        stateManager.animator.SetInteger("Index", 17);   //play idle animation
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        moveInput = stateManager.inputHandler.CheckMove();
        stateManager.jumpTime -= Time.deltaTime;

        //-------CHECK FOR TRANSITIONS---------
        if (stateManager.hitStunned)
        {
            stateManager.SwitchState(stateManager.hitStunnedState);
            return;
        }

        if (stateManager.currentHealth <= 0)
        {
            stateManager.SwitchState(stateManager.dyingState);
            return;
        }

        if(!stateManager.aiming)
        {
            if (stateManager.inputHandler.CheckAttack())
            {
                stateManager.SwitchState(stateManager.airAttackOneState);
                return;
            }
        }
        

        if (stateManager.canGrapple && !stateManager.hookDisabled)
        {
            if (stateManager.inputHandler.CheckGrapple())
            {
                stateManager.SwitchState(stateManager.grapplingState);
                return;
            }     
        }

        if (stateManager.canDash && !stateManager.dashDisabled)
        {
            if (stateManager.inputHandler.CheckDash())
            {
                stateManager.SwitchState(stateManager.dashingState);
                return;
            }
        }

        if (stateManager.GroundCheck())
        {
            if(moveInput != 0)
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

        //-------STATE BEHAVIOUR---------------
        

        stateManager.CheckAiming();
        stateManager.CheckFlip(moveInput);

        
        

        if(stateManager.airJumpCounter < 1)
        {
            if (stateManager.inputHandler.CheckJump())
            {
                stateManager.airJumpCounter++;
                stateManager.Jump();
            }
        }

        if (stateManager.inputHandler.CheckPush())
        {
            stateManager.weapon.Push();
        }

    }

    public override void FixedUpdateState(PlayerStateManager stateManager)
    {
        stateManager.rb.linearVelocity += Physics.gravity.y * stateManager.stats.fallGravity * Time.fixedDeltaTime * Vector3.up;  //stronger force downwards

        

        Vector3 vel = stateManager.rb.linearVelocity;
        float targetVelX = moveInput * stateManager.stats.speed;
        vel.x = Mathf.MoveTowards(vel.x, targetVelX, 80f * Time.deltaTime);


        Vector3 finalVelocity;

        if (stateManager.inputHandler.CheckJumpHeld() && stateManager.rb.linearVelocity.y > 0f && stateManager.airJumpCounter < 1 && (stateManager.jumpTime > 0f))
        {
            finalVelocity = vel + new Vector3(0f, stateManager.stats.jumpPower * 5 * Time.fixedDeltaTime, 0f);
            stateManager.rb.linearVelocity = finalVelocity;
        }
        else
        {
            finalVelocity = vel;
            stateManager.rb.linearVelocity = finalVelocity;
        }
    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        
    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {
        Vector3 direction = new Vector3(stateManager.direction, 0f, 0f);
        foreach (ContactPoint contact in other.contacts)
        {
            if (Vector3.Dot(direction, contact.normal) < -0.1)
            {
                if(Mathf.Abs(stateManager.rb.linearVelocity.x) > stateManager.stats.speed + 1f)
                {
                    stateManager.rb.linearVelocity = new Vector3(stateManager.rb.linearVelocity.x, -20f, 0f);
                }
                
            }
        }
    }

    public override void OnTriggerEnter(PlayerStateManager stateManager, Collider other)
    {

    }
}
