using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        Rigidbody rb = stateManager.rb;
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, rb.linearVelocity.z);
        rb.linearVelocity += Vector3.up * Physics.gravity.y * stateManager.fallGravity * Time.fixedDeltaTime;
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        //-------CHECK FOR TRANSITIONS---------
        if (!stateManager.GroundCheck())
            stateManager.SwitchState(stateManager.airborneState);

        if (stateManager.inputHandler.CheckMove() != 0)
            stateManager.SwitchState(stateManager.runningState);

        if (stateManager.GroundCheck())
        {
            //checking inputhandler's jump will consume the jump buffer, so it must only be called when a jump is actually valid
            if(stateManager.inputHandler.CheckJump())   
            {
                stateManager.Jump();
            }
        }
            
    }

    public override void ExitState(PlayerStateManager stateManager)
    {

    }

    public override void OnCollisionEnter(PlayerStateManager stateManager)
    {

    }
}
