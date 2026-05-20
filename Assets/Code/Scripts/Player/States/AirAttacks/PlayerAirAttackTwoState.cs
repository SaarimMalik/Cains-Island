using UnityEngine;

public class PlayerAirAttackTwoState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.aimIK.weight = 0f;
        stateManager.aiming = false;
        stateManager.CheckFlip(stateManager.inputHandler.CheckMove());
        stateManager.rb.linearVelocity = new Vector3(0f, 0f, 0f); //cancel velocity
        stateManager.animator.SetInteger("Index", 10);
        if(stateManager.lastAttackHit)
        {
            stateManager.rb.useGravity = false;
        }

        stateManager.StopCoroutine(stateManager.dashCDRoutine);
        stateManager.canDash = true;
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        //unfuck first frame of animation
        var stateInfo = stateManager.animator.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsName("AirAttack2")) return;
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
        if (animationProgress > 0.62f && animationProgress < 0.9f)
        {
            if (stateManager.inputHandler.CheckAttack())
            {
                stateManager.SwitchState(stateManager.airAttackThreeState);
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

    public override void OnTriggerEnter(PlayerStateManager stateManager, Collider other)
    {

    }
}
