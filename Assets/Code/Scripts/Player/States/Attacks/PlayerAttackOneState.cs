using UnityEngine;
using System.Collections;

public class PlayerAttackOneState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.CheckFlip(stateManager.inputHandler.CheckMove());
        stateManager.rb.linearVelocity = new Vector3(0f, stateManager.rb.linearVelocity.y, 0f); //cancel horizontal velocity
        stateManager.animator.applyRootMotion = true;
        stateManager.animator.SetInteger("Index", 5);

        stateManager.StopCoroutine(stateManager.dashCDRoutine);
        stateManager.canDash = true;
    }
    
    public override void UpdateState(PlayerStateManager stateManager)
    {
        var stateInfo = stateManager.animator.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsName("Attack1")) return;
        float animationProgress = stateInfo.normalizedTime;

        //-----CHECK FOR TRANSITIONS

        if (stateManager.currentHealth <= 0)
        {
            stateManager.SwitchState(stateManager.dyingState);
            return;
        }

        if (stateManager.canDash && !stateManager.dashDisabled)
        {
            if (stateManager.inputHandler.CheckDash())
            {
                stateManager.SwitchState(stateManager.dashingState);
                return;
            }
        }
        if (animationProgress > 0.22f && animationProgress < 0.9f)
        {
            if (stateManager.inputHandler.CheckAttack())
            {
                stateManager.SwitchState(stateManager.attackTwoState);
            }

            if (stateManager.inputHandler.CheckMove() != 0)
            {
                stateManager.SwitchState(stateManager.runningState);
            }
        }

        if (animationProgress > 0.9f)
        {
            if (stateManager.GroundCheck())
            {
                stateManager.SwitchState(stateManager.idleState);
            }
            else
            {
                stateManager.SwitchState(stateManager.airborneState);
            }
            stateManager.animator.applyRootMotion = false;
            
        }
    }
    public override void FixedUpdateState(PlayerStateManager stateManager)
    {

    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        
    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {

    }
}
