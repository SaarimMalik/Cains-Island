using UnityEngine;
using System.Collections;

public class PlayerAttackOneState : PlayerBaseState
{
    private bool goToNextAttack = false;
    private Enemy targetEnemy = null;
    private ParticleSystem slashEffect = null;
    public override void EnterState(PlayerStateManager stateManager)
    {
        
        targetEnemy = null;
        stateManager.animator.applyRootMotion = false;
        stateManager.rb.linearVelocity = new Vector3(stateManager.rb.linearVelocity.x, 0f, 0f); //cancel horizontal velocity
        stateManager.animator.SetInteger("Index", 5);
        slashEffect = Global.Instance.particle_manager.PlayParticleSystem(Particle.Alvar_Slash, stateManager.slashPoint.position, stateManager.slashPoint.rotation);
        FindClosestEnemy(stateManager);

        if (stateManager.dashCDRoutine != null && targetEnemy != null && targetEnemy.enemyType == EnemyType.E1Troll)
        {
            stateManager.StopCoroutine(stateManager.dashCDRoutine);
            stateManager.canDash = true;
        }
        
        goToNextAttack = false;
        stateManager.comboStep = 1;
        stateManager.comboResetTime = 0f;
    }
    private void FindClosestEnemy(PlayerStateManager stateManager)
    {
        Enemy closestEnemy = null;
        float closestDistance = stateManager.airEnemyNudgeRange;  //only scan in nudge range
        Enemy[] enemiesInRoom = stateManager.g.current_room.enemiesInRoom;

        foreach (Enemy e in enemiesInRoom)
        {
            if (Vector3.Distance(stateManager.transform.position, e.transform.position) < closestDistance && e.gameObject.activeSelf)
            {
                closestEnemy = e;   //update the closest enemy
                closestDistance = Vector3.Distance(stateManager.transform.position, e.transform.position); //update the closest distance 
            }
        }

        if (closestEnemy != null)
        {
            targetEnemy = closestEnemy;
            stateManager.playerCollider.enabled = false;
        }
    }
    public override void UpdateState(PlayerStateManager stateManager)
    {
        var stateInfo = stateManager.animator.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsName("Attack1")) return;
        float animationProgress = stateInfo.normalizedTime;

        if(slashEffect != null)
        {
            slashEffect.transform.position = new Vector3(stateManager.slashPoint.position.x, slashEffect.transform.position.y, slashEffect.transform.position.z);
            //slashEffect.transform.rotation = stateManager.slashPoint.rotation;
        }
        

        //-----CHECK FOR TRANSITIONS
        stateManager.CheckFlip(stateManager.inputHandler.CheckMove());
        //--INTERUPTION SOURCES
        if (stateManager.currentHealth <= 0)
        {
            stateManager.SwitchState(stateManager.dyingState);
            return;
        }
        if(stateManager.inputHandler.CheckJump())
        {
            if(stateManager.airJumpCounter < 1)
            {
                stateManager.airJumpCounter++;
                stateManager.Jump();
            }
            stateManager.SwitchState(stateManager.airborneState);
            return;
        }
        if (stateManager.canDash && !stateManager.dashDisabled)
        {
            if (stateManager.inputHandler.CheckDash())
            {
                stateManager.SwitchState(stateManager.dashingState);
                return;
            }
        }

        //---TRANSITIONS TO NEXT STATE
        if(animationProgress >0f && animationProgress < 0.9f)
        {
            if(stateManager.inputHandler.CheckAttack())
            {
                goToNextAttack = true;  //q next attack
            }
        }

        if (animationProgress > 0.9f)
        {
            if(goToNextAttack || stateManager.inputHandler.CheckAttack())
            {
                stateManager.SwitchState(stateManager.attackTwoState);
            }
            else
            {
                if (stateManager.GroundCheck())
                {
                    if (stateManager.inputHandler.CheckMove() != 0)
                    {
                        stateManager.SwitchState(stateManager.runningState);
                        return;
                    }
                    stateManager.SwitchState(stateManager.idleState);
                }
                else
                {
                    stateManager.SwitchState(stateManager.airborneState);
                }
            }
            
        }
    }
    public override void FixedUpdateState(PlayerStateManager stateManager)
    {
        stateManager.rb.linearVelocity += Physics.gravity.y * stateManager.stats.fallGravity * Time.fixedDeltaTime * Vector3.up;  //stronger force downwards
        stateManager.rb.linearVelocity = new Vector3(stateManager.stats.Attack1VelX * stateManager.direction, stateManager.rb.linearVelocity.y, 0f);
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
