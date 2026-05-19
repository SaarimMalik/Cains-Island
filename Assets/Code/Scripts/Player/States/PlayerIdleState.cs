using System.Collections;
using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.airJumpCounter = 0;

        stateManager.animator.applyRootMotion = false;
        stateManager.animator.SetLayerWeight(1, 1f);
        stateManager.animator.SetInteger("Index", 0);   //play idle animation

        Rigidbody rb = stateManager.rb;
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, rb.linearVelocity.z);
        rb.linearVelocity += Vector3.up * Physics.gravity.y * stateManager.stats.fallGravity * Time.fixedDeltaTime;
        stateManager.comboResetTime = 0f;
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        stateManager.comboResetTime += Time.deltaTime;

        if(stateManager.comboResetTime >  stateManager.comboBufferWindow)
        {
            stateManager.comboStep = 0;
        }
        //-------CHECK FOR TRANSITIONS---------
        if (stateManager.hitStunned)
        {
            stateManager.SwitchState(stateManager.hitStunnedState);
        }   

        if(stateManager.currentHealth <= 0)
        {
            stateManager.SwitchState(stateManager.dyingState);
            return;
        }

        if(!stateManager.aiming)
        {
            if(stateManager.inputHandler.CheckAttack())
            {
                if(stateManager.comboStep == 0 || stateManager.comboStep == 3)
                {
                    stateManager.SwitchState(stateManager.attackOneState);
                }
                else if(stateManager.comboStep == 1)
                {
                    stateManager.SwitchState(stateManager.attackTwoState);
                }
                else if(stateManager.comboStep == 2)
                {
                    stateManager.SwitchState(stateManager.attackThreeState);
                }
                
            }
        }

        if (stateManager.canGrapple && !stateManager.hookDisabled)
        {
            if(stateManager.inputHandler.CheckGrapple())
                stateManager.SwitchState(stateManager.grapplingState);
        }

        if (!stateManager.GroundCheck())    //to airborne
        {
            stateManager.SwitchState(stateManager.airborneState);
            return;
        }
        if(stateManager.canDash && !stateManager.dashDisabled)
        {
            if (stateManager.inputHandler.CheckDash())
            {
                stateManager.SwitchState(stateManager.dashingState);
                return;
            }
        }

        if (stateManager.inputHandler.CheckMove() != 0) //to running
        {
            stateManager.SwitchState(stateManager.runningState);
            return;
        }

        //-------STATE BEHAVIOUR---------
        stateManager.CheckAiming();
        stateManager.CheckFlip(0f);
        


        if (stateManager.GroundCheck())
        {
            //stateManager.rb.linearVelocity = Vector3.zero;
            //checking inputhandler's jump will consume the jump buffer, so it must only be called when a jump is actually valid
            if(stateManager.inputHandler.CheckJump())   
            {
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
        if (stateManager.rb.linearVelocity.y <= 0f)  //we are NOT going up 
        {
            stateManager.rb.linearVelocity = Vector3.zero;
        }
    }

    public override void ExitState(PlayerStateManager stateManager)
    {

    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {

    }

    public override void OnTriggerEnter(PlayerStateManager stateManager, Collider other)
    {

    }
}
