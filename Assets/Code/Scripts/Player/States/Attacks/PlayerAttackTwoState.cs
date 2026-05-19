using UnityEngine;

public class PlayerAttackTwoState : PlayerBaseState
{
    private bool goToNextAttack = false;
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.CheckFlip(stateManager.inputHandler.CheckMove());
        stateManager.rb.linearVelocity = new Vector3(stateManager.rb.linearVelocity.x, 0f, 0f); //cancel horizontal velocity
        stateManager.animator.SetInteger("Index", 6);

        if(stateManager.dashCDRoutine != null)
        {
            stateManager.StopCoroutine(stateManager.dashCDRoutine);
            
        }
        stateManager.canDash = true;
        stateManager.comboStep = 2;
        goToNextAttack = false;
        stateManager.comboResetTime = 0f;
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        float animationProgress = stateManager.animator.GetCurrentAnimatorStateInfo(0).normalizedTime;

        //-----CHECK FOR TRANSITIONS
        stateManager.CheckFlip(stateManager.inputHandler.CheckMove());
        //--INTERUPTION SOURCES
        if (stateManager.currentHealth <= 0)
        {
            stateManager.SwitchState(stateManager.dyingState);
            return;
        }
        if (stateManager.inputHandler.CheckJump())
        {
            if (stateManager.airJumpCounter < 1)
            {
                stateManager.airJumpCounter++;
                stateManager.Jump();
            }
            stateManager.SwitchState(stateManager.airborneState);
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

        if (animationProgress > 0f && animationProgress < 0.9f)
        {
            if (stateManager.inputHandler.CheckAttack())
            {
                goToNextAttack = true;  //q next attack
            }
        }

        if (animationProgress > 0.9f)
        {
            if (goToNextAttack || stateManager.inputHandler.CheckAttack())
            {
                stateManager.SwitchState(stateManager.attackThreeState);
            }
            else
            {
                if (stateManager.GroundCheck())
                {
                    if (stateManager.inputHandler.CheckMove() != 0)
                    {
                        stateManager.SwitchState(stateManager.runningState);
                        return;
                    }
                    stateManager.SwitchState(stateManager.idleState);
                }
                else
                {
                    stateManager.SwitchState(stateManager.airborneState);
                }
            }

        }
    }
    public override void FixedUpdateState(PlayerStateManager stateManager)
    {
        stateManager.rb.linearVelocity += Physics.gravity.y * stateManager.stats.fallGravity * Time.fixedDeltaTime * Vector3.up;  //stronger force downwards
        stateManager.rb.linearVelocity = new Vector3(stateManager.stats.Attack1VelX * stateManager.direction, stateManager.rb.linearVelocity.y, 0f);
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
