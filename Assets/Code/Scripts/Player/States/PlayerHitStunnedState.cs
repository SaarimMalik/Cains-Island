using UnityEngine;

public class PlayerHitStunnedState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.animator.SetInteger("Index", 8);
        stateManager.rb.linearVelocity = new Vector3(0f, stateManager.rb.linearVelocity.y, 0f); //kill horizontal velocity
        stateManager.inputHandler.inputDisabled = true;

        stateManager.playerAudio.PlayHitStunned();
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        var stateInfo = stateManager.animator.GetCurrentAnimatorStateInfo(0);
        //if (!stateInfo.IsName("AirAttack1")) return;
        float animationProgress = stateInfo.normalizedTime;
        if (animationProgress > 0.9f) //animation over
        {
            if (stateManager.currentHealth <= 0)
            {
                stateManager.SwitchState(stateManager.dyingState);
                return;
            }

            if (stateManager.GroundCheck())
            {
                stateManager.SwitchState(stateManager.idleState);
            }
            else
            {
                stateManager.SwitchState(stateManager.airborneState);
            }
        }
    }
    public override void FixedUpdateState(PlayerStateManager stateManager)
    {
        
    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        stateManager.hitStunned = false;
        stateManager.inputHandler.inputDisabled = false;
    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {

    }

    public override void OnTriggerEnter(PlayerStateManager stateManager, Collider other)
    {

    }
}
