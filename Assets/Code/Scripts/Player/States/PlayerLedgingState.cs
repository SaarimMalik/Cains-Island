using UnityEngine;

public class PlayerLedgingState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.aiming = false;
        stateManager.aimIK.weight = 0f;
        stateManager.animator.applyRootMotion = true;
        stateManager.animator.SetInteger("Index", 2);

        stateManager.rb.isKinematic = true;
        stateManager.rb.position = new Vector3(stateManager.rb.position.x, stateManager.rb.position.y + 1f, 0f); //offset upwards
    }
    public override void UpdateState(PlayerStateManager stateManager)
    {
        //------CHECK FOR TRANSITIONS
        if(stateManager.hitStunned)
        {
            stateManager.SwitchState(stateManager.hitStunnedState);
        }

        if (stateManager.currentHealth <= 0)
        {
            stateManager.SwitchState(stateManager.dyingState);
            return;
        }

        if (stateManager.animator.GetCurrentAnimatorStateInfo(0).normalizedTime >=0.9) //animation complete
        {
            stateManager.SwitchState(stateManager.idleState);
        }
    }
    public override void FixedUpdateState(PlayerStateManager stateManager)
    {

    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        stateManager.animator.applyRootMotion = false;
        stateManager.rb.isKinematic = false;
    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {

    }

    public override void OnTriggerEnter(PlayerStateManager stateManager, Collider other)
    {
       
    }
}
