using DG.Tweening;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

public enum E1_State
{
    Roaming,
    Pursuing,
    Attacking
}

public class GroundEnemy1 : Enemy<E1_State>
{
    private float enemyWidth;
    private float enemyHeight;

    private float pursueRange = 6.5f;
    private float attackRange = 2f;

    private float roamSpeed = 2.5f;
    private float pursueSpeed = 5f;

    // Actions:
    private EnemyAction a_roam;

    private EnemyAction a_pursueWalk;
    private EnemyAction a_pursueJump;
    private EnemyAction a_pursueKickDirt;

    private EnemyAction a_attack1;
    private EnemyAction a_attack2;
    private EnemyAction a_attackLunge;

    public override void DefineStatesAndActions()
    {
        // States:
        stateStart = new UnityAction[3];
        stateUpdate = new UnityAction[3];

        stateStart[(int)E1_State.Roaming] = RoamStart;
        stateStart[(int)E1_State.Pursuing] = PursueStart;
        stateStart[(int)E1_State.Attacking] = AttackStart;

        stateUpdate[(int)E1_State.Roaming] = RoamUpdate;
        stateUpdate[(int)E1_State.Pursuing] = PursueUpdate;
        stateUpdate[(int)E1_State.Attacking] = AttackUpdate;

        // Actions:
        a_roam = new EnemyAction(this);
        a_roam.action = A_ROAM;
    }

    private IEnumerator A_ROAM()
    {
        bool skipWalk = false;

        bool walkLeft = true;
        if (Random.Range(0, 2) == 0)
            walkLeft = false;

        float distance = Random.Range(2f, 3f);

        Vector2 offset = new Vector2(distance, 0);
        if (walkLeft)
            offset *= -1f;

        Vector2 targetPoint = (Vector2)transform.position + offset;

        Vector2 checkOffset = new Vector2((enemyWidth / 2f) - 0.1f, (-enemyHeight / 2f) + 0.1f);
        if (walkLeft)
            checkOffset = new Vector2((-enemyWidth / 2f) + 0.1f, (-enemyHeight / 2f) + 0.1f);

        if (g.math.IsObjectAtPoint(targetPoint + checkOffset, g.groundLayer))
        {
            walkLeft = !walkLeft;
            offset *= -1f;
            checkOffset = new Vector2(checkOffset.x * -1f, checkOffset.y);
            targetPoint = (Vector2)transform.position + offset;

            if (g.math.IsObjectAtPoint(targetPoint + checkOffset, g.groundLayer))
            {
                skipWalk = true;
            }
        }

        if (!skipWalk)
        {
            spriteRenderer.flipX = !walkLeft;

            transform.DOMove((Vector3)targetPoint, 2.5f / roamSpeed).SetEase(Ease.Linear).SetId(actionTweenID);

            yield return new WaitForSeconds(1f);
        }
        else
        {
            spriteRenderer.flipX = !spriteRenderer.flipX;
        }

        float waitTime = Random.Range(1.5f, 3f);

        yield return new WaitForSeconds(waitTime);
    }

    public override void OnSpawn()
    {
        enemyWidth = solidCollider.bounds.size.x;
        enemyHeight = solidCollider.bounds.size.y;
    }

    public override void OnUpdate()
    {
        
    }

    private void RoamStart()
    {
        Debug.Log(a_roam.action);
        //StartAction(a_roam);
    }

    private void RoamUpdate()
    {
        if (Vector2.Distance(g.player.transform.position, transform.position) <= pursueRange)
        {
            ChangeState(E1_State.Pursuing);

            if (performingAction)
            {
                currentAction.Stop();
                KillActionTweens();
            }

            return;
        }

        if (!performingAction)
        {
            StartAction(a_roam);
        }
    }

    private void PursueStart()
    {

    }

    private void PursueUpdate()
    {
        if (Vector2.Distance(g.player.transform.position, transform.position) > pursueRange)
        {
            ChangeState(E1_State.Roaming);

            return;
        }
    }

    private void AttackStart()
    {

    }

    private void AttackUpdate()
    {

    }

    public override void OnHurt(int damage)
    {
        
    }

    public override IEnumerator OnDeath()
    {
        yield return null;
    }
}
