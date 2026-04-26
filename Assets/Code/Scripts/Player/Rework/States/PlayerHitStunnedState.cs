using UnityEngine;

public class PlayerHitStunnedState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        //play hitstun animation
        stateManager.rb.linearVelocity = new Vector3(0f, stateManager.rb.linearVelocity.y, 0f); //kill horizontal velocity
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        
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
