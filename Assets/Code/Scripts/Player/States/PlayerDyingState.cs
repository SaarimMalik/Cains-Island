using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerDyingState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager stateManager)
    {
        stateManager.animator.applyRootMotion = false;
        stateManager.animator.SetInteger("Index", 13);
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        var stateInfo = stateManager.animator.GetCurrentAnimatorStateInfo(0);
        if(!stateInfo.IsName("deathTemp")) return;

        if (stateInfo.normalizedTime > 0.9f)
        {
            stateManager.g.ResetCurrentScene();
            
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

    public override void OnTriggerEnter(PlayerStateManager stateManager, Collider other)
    {

    }
}
