using Unity.VisualScripting;
using UnityEngine;

public class PlayerRunningState : PlayerBaseState
{
    SoundEffect runningSound;
    float moveInput;
    public override void EnterState(PlayerStateManager stateManager)
    {
        //---SOUND---
        stateManager.playerAudio.PlayRunning();

        stateManager.animator.applyRootMotion = false;
        
        if (stateManager.aiming && moveInput != stateManager.direction)
        {
            stateManager.animator.SetInteger("Index", 20); //backwards running animation
        }
        else if (stateManager.aiming && moveInput == stateManager.direction)
        {
            stateManager.animator.SetInteger("Index", 1); //forwards running animation
        }
        else
        {
            stateManager.animator.SetInteger("Index", 1); //forwards running animation

        }

            stateManager.airJumpCounter = 0;
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        moveInput = stateManager.inputHandler.CheckMove();

        if (stateManager.aiming && moveInput != stateManager.direction)
        {
            stateManager.animator.SetInteger("Index", 20); //backwards running animation
        }
        else if(stateManager.aiming && moveInput == stateManager.direction)
        {
            stateManager.animator.SetInteger("Index", 1); //forwards running animation
        }

        //-------CHECK FOR TRANSITIONS---------
        if (stateManager.hitStunned)
        {
            stateManager.SwitchState(stateManager.hitStunnedState);
        }

        if (stateManager.currentHealth <= 0)
        {
            stateManager.SwitchState(stateManager.dyingState);
            return;
        }

        if (!stateManager.aiming)
        {
            if (stateManager.inputHandler.CheckAttack())
            {
                stateManager.SwitchState(stateManager.attackOneState);
                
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

        if (!stateManager.GroundCheck())
        {
            stateManager.SwitchState(stateManager.airborneState);
            return;
        }

        if (moveInput == 0)
        {
            stateManager.SwitchState(stateManager.idleState);
            return;
        }

        //-------STATE BEHAVIOUR---------------
        stateManager.CheckAiming();
        stateManager.CheckFlip(moveInput);

        
        

        if (stateManager.GroundCheck())
        {
            //checking inputhandler's jump will consume the jump buffer, so it must only be called when a jump is actually valid
            if (stateManager.inputHandler.CheckJump())
            {
                stateManager.Jump();
            }
        }

        if(stateManager.inputHandler.CheckPush())
        {
            stateManager.weapon.Push();
        }
    }

    public override void FixedUpdateState(PlayerStateManager stateManager)
    {
        Vector3 vel = stateManager.rb.linearVelocity;
        float targetVelX = moveInput * stateManager.stats.speed;
        vel.x = Mathf.MoveTowards(vel.x, targetVelX, 80f * Time.deltaTime);

        Vector3 finalVelocity = vel + stateManager.pushVelocity * Time.deltaTime;
        stateManager.rb.linearVelocity = finalVelocity;
    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        stateManager.playerAudio.StopRunning();
    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {

    }

    public override void OnTriggerEnter(PlayerStateManager stateManager, Collider other)
    {

    }
}
