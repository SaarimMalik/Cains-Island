using UnityEngine;

public class PlayerAimTutorialState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.animator.SetInteger("Index", 0);
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        stateManager.CheckAiming();
        stateManager.CheckFlip(stateManager.inputHandler.CheckMove());
    }
    public override void FixedUpdateState(PlayerStateManager stateManager)
    {
        stateManager.rb.linearVelocity = Vector3.zero;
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
