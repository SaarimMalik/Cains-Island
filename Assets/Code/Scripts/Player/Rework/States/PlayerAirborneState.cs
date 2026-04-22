using UnityEngine;

public class PlayerAirborneState : PlayerBaseState
{

    public override void EnterState(PlayerStateManager stateManager)
    {

    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        float moveInput = stateManager.inputHandler.CheckMove();

        //-------CHECK FOR TRANSITIONS---------
        if (stateManager.GroundCheck())
        {
            if(moveInput != 0)
            {
                stateManager.SwitchState(stateManager.runningState);
            }
            else
            {
                stateManager.SwitchState(stateManager.idleState);
            }
        }

        //-------STATE BEHAVIOUR---------------
        stateManager.rb.linearVelocity += Vector3.up * Physics.gravity.y * stateManager.fallGravity * Time.fixedDeltaTime;  //stronger force downwards potentially

        Vector3 vel = stateManager.rb.linearVelocity;
        float targetVelX = moveInput * stateManager.speed;
        vel.x = Mathf.MoveTowards(vel.x, targetVelX, 80f * Time.deltaTime);
        stateManager.rb.linearVelocity = vel;

        if(stateManager.airJumpCounter < 1)
        {
            if (stateManager.inputHandler.CheckJump())
            {
                stateManager.Jump();
                stateManager.airJumpCounter++;
            }
        }
        
    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        stateManager.airJumpCounter = 0;
    }

    public override void OnCollisionEnter(PlayerStateManager stateManager)
    {

    }
}
