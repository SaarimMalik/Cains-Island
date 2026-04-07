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

public class E1_Troll : Enemy<E1_State>
{
    private float pursueSpotRange = 6.5f;
    private float pursueStayRange = 8f;
    private float attackSpotRange = 2f;
    private float attackStayRange = 3f;

    private float roamSpeed = 2.5f;
    private float pursueSpeed = 5f;

    private Transform footPosition;

    [SerializeField] private Transform[] roamingNodes;
    private Transform currentRoamingNode;

    // Actions:
    private EnemyAction a_roam;

    private EnemyAction a_pursue;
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

        a_pursue = new EnemyAction(this);
        a_pursue.action = A_PURSUE;
    }

    private IEnumerator A_ROAM()
    {
        bool skipWalk = false;

        int random = Random.Range(0, roamingNodes.Length);
        if (roamingNodes[random] == currentRoamingNode)
            skipWalk = true;

        if (!skipWalk)
        {
            FoundPath path = FindPathToPoint(roamingNodes[random].position, false, 3f);

            for (int i = 0; i < path.pathNodes.Count; i++)
            {
                yield return WalkToGroundNode(path.pathNodes[i], footPosition, roamSpeed);
            }
        }
        else
        {
            spriteRenderer.flipX = !spriteRenderer.flipX;
        }

        float waitTime = Random.Range(2f, 4f);

        yield return new WaitForSeconds(waitTime);
    }

    private IEnumerator A_PURSUE()
    {
        FoundPath path = FindPathToPoint(g.player.transform.position, false, 3f);

        if (path.pathNodes.Count == 0)
            yield break;

        yield return WalkToGroundNode(path.pathNodes[0], footPosition, pursueSpeed);
    }

    public override void OnSpawn()
    {
        footPosition = transform.GetChild(2);
    }

    public override void OnUpdate()
    {
        
    }

    public override void OnFixedUpdate()
    {
        rb.AddForce(Vector3.down * 20f, ForceMode.Acceleration);
    }

    private void RoamStart()
    {
        Debug.Log(a_roam.action);
        //StartAction(a_roam);
    }

    private void RoamUpdate()
    {
        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance <= pursueSpotRange)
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
        //StartAction(a_pursue);
    }

    private void PursueUpdate()
    {
        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance > pursueStayRange)
        {
            QueueEventAfterAction(() => { ChangeState(E1_State.Roaming); });

            return;
        }
        else if (playerDistance <= attackSpotRange)
        {
            QueueEventAfterAction(() => { ChangeState(E1_State.Attacking); });

            return;
        }

        if (!performingAction)
        {
            Debug.Log("started");

            StartAction(a_pursue);
        }
    }

    private void AttackStart()
    {

    }

    private void AttackUpdate()
    {
        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance > attackStayRange)
        {
            QueueEventAfterAction(() => { ChangeState(E1_State.Pursuing); });

            return;
        }
    }

    public override void OnHurt(int damage)
    {
        
    }

    public override IEnumerator OnDeath()
    {
        yield return null;
    }
}
