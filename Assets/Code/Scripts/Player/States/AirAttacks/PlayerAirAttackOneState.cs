using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class PlayerAirAttackOneState : PlayerBaseState
{
    private bool goToNextAttack = false;
    private Enemy targetEnemy = null;
    private bool hitEnemy = false;
    private bool bounceReady = true;
    private Coroutine bounceCDRoutine = null;
    public override void EnterState(PlayerStateManager stateManager)
    {
        
        targetEnemy = null;
        goToNextAttack = false;
        hitEnemy = false;

        stateManager.weapon.transform.position = stateManager.airMeleePoint.position;
        stateManager.weapon.transform.rotation = stateManager.airMeleePoint.rotation;
        stateManager.aimIK.weight = 0f;
        stateManager.aiming = false;
        stateManager.CheckFlip(stateManager.inputHandler.CheckMove());
        stateManager.animator.SetInteger("Index", 9);

        FindClosestEnemy(stateManager);
        if(targetEnemy != null) //if a target enemy was found
        {
            stateManager.rb.linearVelocity = new Vector3(0f, 0f, 0f); //cancel velocity 
            Vector3 dashDir = stateManager.g.math.AToB(stateManager.transform.position, targetEnemy.transform.position).normalized;
            if(dashDir.x > 0f)
            {
                stateManager.FlipDir(true);
            }
            else
            {

                stateManager.FlipDir(false);

            }
            if(Vector3.Distance(stateManager.transform.position, targetEnemy.transform.position) <= stateManager.airEnemyMeleeRange)
            {
                stateManager.rb.linearVelocity += dashDir * stateManager.airSmallNudgePower;
            }
            else
            {
                stateManager.rb.linearVelocity += dashDir * stateManager.airNudgePower; //dash towards target enemy
            }
        }
    }

    private void FindClosestEnemy(PlayerStateManager stateManager)
    {
        Enemy closestEnemy = null;
        float closestDistance = stateManager.airEnemyNudgeRange;  //only scan in nudge range
        Enemy[] enemiesInRoom = stateManager.g.current_room.enemiesInRoom;

        foreach(Enemy e in enemiesInRoom)
        {
            if(Vector3.Distance(stateManager.transform.position, e.transform.position) < closestDistance && e.gameObject.activeSelf)
            {
                closestEnemy = e;   //update the closest enemy
                closestDistance = Vector3.Distance(stateManager.transform.position, e.transform.position); //update the closest distance 
            }
        }

        if(closestEnemy !=null)
        {
            if(!Physics.Raycast(stateManager.transform.position, stateManager.g.math.AToB(stateManager.transform.position, closestEnemy.transform.position).normalized, Vector3.Distance(stateManager.transform.position, closestEnemy.transform.position), stateManager.stats.whatIsWalkable))
            {
                targetEnemy = closestEnemy;
                stateManager.playerCollider.enabled = false;
            }
        }
    }

    public override void UpdateState(PlayerStateManager stateManager)
    {
        //unfuck first frame of animation
        var stateInfo = stateManager.animator.GetCurrentAnimatorStateInfo(0);
        stateManager.CheckFlip(stateManager.inputHandler.CheckMove());
        if (!stateInfo.IsName("AirAttack1")) return;
        float animationProgress = stateInfo.normalizedTime;

        //-----CHECK FOR TRANSITIONS

        if (stateManager.currentHealth <= 0)
        {
            stateManager.SwitchState(stateManager.dyingState);
            return;
        }
        if(stateManager.inputHandler.CheckJump())
        {
            if(stateManager.airJumpCounter < 1)
            {
                stateManager.Jump();
                stateManager.airJumpCounter++;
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

        if (animationProgress > 0f && animationProgress < 0.9f)
        {
            if (stateManager.inputHandler.CheckAttack())
            {
                goToNextAttack = true;
            }
        }

        if (animationProgress > 0.9f) // animation finished
        {
            stateManager.animator.applyRootMotion = false;
            if(goToNextAttack || stateManager.inputHandler.CheckAttack())
            {
                stateManager.SwitchState(stateManager.airAttackOneState); //re-enter this state
            }
            else
            {
                stateManager.SwitchState(stateManager.airborneState);
            }
                
        }
    }

    private IEnumerator BounceCooldown()
    {
        bounceReady = false;
        yield return new WaitForSeconds(0.5f);
        
        bounceReady = true;
        bounceCDRoutine = null;
    }

    private void Bounce(PlayerStateManager stateManager)
    {
        if(targetEnemy != null)
        {
            if(targetEnemy.transform.position.x > stateManager.transform.position.x) //enemy to our right
            {
                stateManager.rb.linearVelocity = Vector3.zero;
                stateManager.rb.linearVelocity += new Vector3(-15f, 15f, 0f);
                Debug.Log("Fired Right");
                
            }
            else // enemy to our left
            {
                stateManager.rb.linearVelocity = Vector3.zero;
                stateManager.rb.linearVelocity += new Vector3(15f, 15f, 0f);
                Debug.Log("Fired Left");
            }
        }
        
        hitEnemy = true;
        if(bounceCDRoutine == null)
        {
            stateManager.StartCoroutine(BounceCooldown());
        }
    }
    public override void FixedUpdateState(PlayerStateManager stateManager)
    {
        if (targetEnemy != null) return;
        stateManager.rb.linearVelocity += Physics.gravity.y * stateManager.stats.fallGravity * Time.fixedDeltaTime * Vector3.up;
    }

    public override void ExitState(PlayerStateManager stateManager)
    {
        stateManager.weapon.transform.position = stateManager.weaponAttackTransform.position;
        stateManager.weapon.transform.rotation = stateManager.weaponAttackTransform.rotation;
        stateManager.animator.SetInteger("Index", 0);
        stateManager.playerCollider.enabled = true;
    }

    public override void OnCollisionEnter(PlayerStateManager stateManager, Collision other)
    {
        
    }

    public override void OnTriggerEnter(PlayerStateManager stateManager, Collider other)
    {
        
        if (other.gameObject.CompareTag("Enemy") && !hitEnemy && bounceReady)
        {
            Bounce(stateManager);
        }
    }


}
