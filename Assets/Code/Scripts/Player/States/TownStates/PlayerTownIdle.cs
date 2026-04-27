using UnityEngine;

public class PlayerTownIdle : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.weapon.transform.position = stateManager.weaponAttackTransform.position;
        stateManager.weapon.transform.rotation = stateManager.weaponAttackTransform.rotation;
        stateManager.animator.applyRootMotion = false;
        stateManager.aimIK.weight = 0f;
        stateManager.animator.SetLayerWeight(1, 0f);
        stateManager.animator.SetInteger("Index", 0);
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {

    }

    public override void FixedUpdateState(PlayerStateManager stateManager)
    {
        if(stateManager.inputHandler.CheckMove() != 0 || stateManager.inputHandler.CheckTownMoveVertical() != 0)
        {
            stateManager.SwitchState(stateManager.townMoveState);
        }
    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        
    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {
        
    }
}
