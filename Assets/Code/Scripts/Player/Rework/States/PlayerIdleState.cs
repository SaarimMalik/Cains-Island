using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.rb.linearVelocity = Vector3.zero;
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        if (stateManager.inputHandler.CheckMove() != 0)
            stateManager.SwitchState(stateManager.runningState);
    }

    public override void ExitState(PlayerStateManager stateManager)
    {

    }

    public override void OnCollisionEnter(PlayerStateManager stateManager)
    {

    }
}
