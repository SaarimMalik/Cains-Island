using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum E2_State
{
    Roaming,
    Pursuing,
    Attacking
}

public class E2_Flying : Enemy<E2_State>
{
    private const float PURSUE_SPOT_RANGE = 9f;
    private const float PURSUE_STAY_RANGE = 12f;

    private const float ATTACK_SPOT_RANGE = 6f;
    private const float ATTACK_INIT_RANGE = 6.5f;
    private const float ATTACK_STAY_RANGE = 8f;

    private const float ROAM_SPEED = 3.5f;
    private const float PURSUE_SPEED = 7f;

    private PathNode[] roamingNodes;
    private PathNode currentRoamingNode;

    private int faceDirection = 1;

    private Coroutine flyRoamRoutine;

    private float sinTimer = 0f;

    // Actions:
    EnemyAction a_roam;

    EnemyAction a_pursue;
    EnemyAction a_throwBone;

    EnemyAction a_attack;

    public override void DefineStatesAndActions()
    {
        // States:
        stateStart = new UnityAction[3];
        stateUpdate = new UnityAction[3];

        stateStart[(int)E2_State.Roaming] = RoamStart;
        stateStart[(int)E2_State.Pursuing] = PursueStart;
        stateStart[(int)E2_State.Attacking] = AttackStart;

        stateUpdate[(int)E2_State.Roaming] = RoamUpdate;
        stateUpdate[(int)E2_State.Pursuing] = PursueUpdate;
        stateUpdate[(int)E2_State.Attacking] = AttackUpdate;

        // Actions:
        a_roam = new EnemyAction(this);
        a_roam.action = A_ROAM;

        a_pursue = new EnemyAction(this);
        a_pursue.action = A_PURSUE;
        
        a_throwBone = new EnemyAction(this);
        a_throwBone.action = A_THROW_BONE;

        a_attack = new EnemyAction(this);
        a_attack.action = A_ATTACK;
    }

    private IEnumerator A_ROAM()
    {
        bool skipWalk = false;

        int random = Random.Range(0, roamingNodes.Length);
        if (roamingNodes[random] == currentRoamingNode)
            skipWalk = true;

        if (!skipWalk)
        {
            FoundPath path = FindPathToPoint(roamingNodes[random].position, true, 3f, 10);

            if (!path.foundTarget)
            {
                roamingNodes = null;
                yield break;
            }

            yield return FlyThroughPath(path, ROAM_SPEED, true);
        }
        else
        {
            spriteRenderer.flipX = !spriteRenderer.flipX;
        }

        float waitTime = Random.Range(0.5f, 0.85f);

        yield return new WaitForSeconds(waitTime);
    }

    private IEnumerator A_PURSUE()
    {
        Vector2 toPlayer = g.math.AToB(transform.position, g.player.transform.position).normalized;
        if (toPlayer.x < 0)
        {
            spriteRenderer.flipX = false;
            faceDirection = -1;
        }
        else
        {
            spriteRenderer.flipX = true;
            faceDirection = 1;
        }

        FoundPath path = FindPathToPoint(g.player.transform.position + new Vector3(0, 4f), true, 4f, 2);

        if (path == null)
            yield break;

        if (path.pathNodes.Count < 2)
            yield break;

        yield return FlyThroughPath(path, PURSUE_SPEED, false);
    }

    private IEnumerator A_THROW_BONE()
    {
        yield return null;
    }

    private IEnumerator A_ATTACK()
    {
        yield return null;
    }

    public override void OnSpawn()
    {

    }

    private void FindHome()
    {
        Rect area = new Rect(transform.position, new Vector2(6f, 3f));
        List<PathNode> nodes = new List<PathNode>();

        for (int i = 0; i < area.height; i++)
        {
            for (int j = 0; j < area.width; j++)
            {
                float startX = transform.position.x - (area.width / 2f);
                float startY = transform.position.y + (area.height / 2f);

                PathNode node = AirNodeClosestToPoint(new Vector2(startX + j, startY - i), 2f);

                if (!g.ArrayContainsObject(nodes.ToArray(), node))
                {
                    nodes.Add(node);
                }
            }
        }

        if (nodes.Count > 1)
            roamingNodes = nodes.ToArray();
    }

    public override void OnUpdate()
    {
        if (!pathfinding)
            sinTimer += Time.deltaTime;

        if (roamingNodes == null)
        {
            FindHome();
        }

        if (spriteRenderer.flipX)
            faceDirection = 1;
        else
            faceDirection = -1;

        spriteObject.transform.localPosition = new Vector3(0, 0.2f * Mathf.Sin(sinTimer * 3f));
    }

    private void RoamStart()
    {
        rb.linearVelocity = Vector3.zero;

        pathfinding = false;
    }

    private void RoamUpdate()
    {
        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance <= PURSUE_SPOT_RANGE)
        {
            ChangeState(E2_State.Pursuing);

            if (performingAction)
            {
                currentAction.Stop();
                KillActionTweens();

                rb.linearVelocity = Vector3.zero;
            }

            return;
        }

        if (!performingAction && roamingNodes != null)
        {
            StartAction(a_roam);
        }
    }

    private void PursueStart()
    {
        pathfinding = false;
    }

    private void PursueUpdate()
    {
        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance > PURSUE_STAY_RANGE)
        {
            ChangeState(E2_State.Roaming);
            rb.linearVelocity = Vector3.zero;

            return;
        }
        else if (playerDistance <= ATTACK_SPOT_RANGE)
        {
            ChangeState(E2_State.Attacking);
            rb.linearVelocity = Vector3.zero;

            return;
        }

        if (!performingAction)
        {
            StartAction(a_pursue);
        }
    }

    private void AttackStart()
    {
        rb.linearVelocity = Vector3.zero;

        pathfinding = false;
    }

    private void AttackUpdate()
    {
        rb.linearVelocity = Vector3.zero;

        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance > ATTACK_STAY_RANGE)
        {
            QueueEventAfterAction(() => { ChangeState(E2_State.Pursuing); });

            return;
        }

        if (!performingAction)
        {
            if (playerDistance > ATTACK_INIT_RANGE)
            {
                StartAction(a_pursue);
            }
            else
            {
                StartAction(a_attack);
            }
        }
    }

    public override void OnFixedUpdate()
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
