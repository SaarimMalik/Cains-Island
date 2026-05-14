using UnityEngine;

public class PlayerAirAttackOneState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.aimIK.weight = 0f;
        stateManager.aiming = false;
        stateManager.CheckFlip(stateManager.inputHandler.CheckMove());
        stateManager.rb.linearVelocity = new Vector3(0f, 0f, 0f); //cancel velocity 
        stateManager.animator.SetInteger("Index", 9);
        stateManager.rb.useGravity = false;

        stateManager.lastAttackHit = false;

        if (stateManager.dashCDRoutine != null)
        {
            stateManager.StopCoroutine(stateManager.dashCDRoutine);

        }
        stateManager.canDash = true;
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        //unfuck first frame of animation
        var stateInfo = stateManager.animator.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsName("AirAttack1")) return;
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
        if (animationProgress > 0.7f && animationProgress < 0.9f)
        {
            if (stateManager.inputHandler.CheckAttack())
            {
                stateManager.SwitchState(stateManager.airAttackTwoState);
            }

            //if (stateManager.inputHandler.CheckMove() != 0)
            //{
            //    stateManager.SwitchState(stateManager.airborneState);
            //}
        }

        if (animationProgress > 0.9f) // animation finished
        {
            stateManager.animator.applyRootMotion = false;
            stateManager.SwitchState(stateManager.airborneState);
        }
    }
    public override void FixedUpdateState(PlayerStateManager stateManager)
    {

    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        stateManager.rb.useGravity = true;
    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {

    }
}
