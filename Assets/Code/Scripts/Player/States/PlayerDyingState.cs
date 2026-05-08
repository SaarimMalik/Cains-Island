using UnityEngine;

public class PlayerDyingState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.animator.applyRootMotion = false;
        stateManager.animator.SetInteger("Index", 13);
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        if(stateManager.animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.9f)
        {
            //game over screen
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
