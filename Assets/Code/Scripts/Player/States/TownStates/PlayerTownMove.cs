using UnityEngine;

public class PlayerTownMove : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.animator.applyRootMotion = false;
        stateManager.aimIK.weight = 0f;
        stateManager.animator.SetLayerWeight(1, 0f);
        stateManager.animator.SetInteger("Index", 1);
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {

    }

    public override void FixedUpdateState(PlayerStateManager stateManager)
    {
        stateManager.rb.angularVelocity = Vector3.zero;
        Vector3 camForward = stateManager.g.cam.transform.forward;
        Vector3 camRight = stateManager.g.cam.transform.right;

        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();


        float moveX = stateManager.inputHandler.CheckMove();
        float moveZ = stateManager.inputHandler.CheckTownMoveVertical();

        if(moveX == 0 && moveZ == 0)
        {
            stateManager.SwitchState(stateManager.townIdleState);
            return;
        }

        Vector3 vel = stateManager.rb.linearVelocity;
        Vector3 targetVel = (camForward * moveZ + camRight * moveX) * stateManager.stats.speed;
        targetVel.y = 0f;
        vel = Vector3.MoveTowards(vel, targetVel, 80f * Time.deltaTime);

        stateManager.rb.rotation = Quaternion.RotateTowards(stateManager.rb.rotation, Quaternion.LookRotation(-targetVel), 360f * Time.deltaTime);
        stateManager.rb.linearVelocity = vel;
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
