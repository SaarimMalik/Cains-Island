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
    private const float PURSUE_SPOT_RANGE = 6.5f;
    private const float PURSUE_STAY_RANGE = 8f;
    private const float ATTACK_SPOT_RANGE = 2f;
    private const float ATTACK_STAY_RANGE = 3f;

    private const float ROAM_SPEED = 2.5f;
    private const float PURSUE_SPEED = 5f;

    private const float ENRAGED_PURSUE_SPEED = 7.5f;

    private float enrageValue = 0f;
    private const float ENRAGE_MAX_VALUE = 10f;
    private float enragedTimer = 0f;
    private bool isEnraged = false;

    [HideInInspector] public int faceDirection = 1;

    private Transform footPosition;

    private MeshCollider homeCollider;
    [SerializeField] private Transform[] roamingNodes;
    private Transform currentRoamingNode;

    [SerializeField] private ParticleSystem kickDirtPS;
    [SerializeField] private BoxCollider kickDirtCollider;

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

        a_pursueKickDirt = new EnemyAction(this);
        a_pursueKickDirt.action = A_PURSUE_KICK_DIRT;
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
                yield return WalkToGroundNode(path.pathNodes[i], footPosition, ROAM_SPEED);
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

        yield return WalkToGroundNode(path.pathNodes[0], footPosition, isEnraged ? ENRAGED_PURSUE_SPEED : PURSUE_SPEED);
    }

    private IEnumerator A_PURSUE_KICK_DIRT()
    {
        yield return new WaitForSeconds(0.25f);

        kickDirtPS.Play();
        kickDirtCollider.gameObject.SetActive(true);
        kickDirtCollider.transform.DOLocalMove(kickDirtCollider.transform.position + (new Vector3(faceDirection, 1).normalized * 2f), 0.5f);

        yield return new WaitForSeconds(0.5f);

        kickDirtCollider.gameObject.SetActive(false);
    }

    public override void OnSpawn()
    {
        footPosition = transform.GetChild(2);
    }

    private void OnEnrage()
    {
        enragedTimer = 10f;
        enrageValue = 0;

        Debug.Log("enraged");
    }

    public override void OnUpdate()
    {
        if (spriteRenderer.flipX)
            faceDirection = 1;
        else
            faceDirection = -1;

        if (enrageValue >= ENRAGE_MAX_VALUE)
        {
            OnEnrage();
        }

        if (enragedTimer > 0f)
        {
            enragedTimer -= Time.deltaTime;
            isEnraged = true;
            spriteRenderer.color = Color.red;
        }
        else
        {
            isEnraged = false;
            spriteRenderer.color = Color.white;
        }
    }

    public override void OnFixedUpdate()
    {
        rb.AddForce(Vector3.down * 20f, ForceMode.Acceleration);
    }

    private void RoamStart()
    {
        Debug.Log("roam start");

        if (isEnraged)
        {
            enragedTimer = 0f;
        }
    }

    private void RoamUpdate()
    {
        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance <= PURSUE_SPOT_RANGE)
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

        if (enrageValue > 0f && enragedTimer <= 0f)
        {
            enrageValue -= Time.deltaTime;
        }
    }

    private void PursueStart()
    {
        //StartAction(a_pursue);
    }

    private void PursueUpdate()
    {
        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance > PURSUE_STAY_RANGE)
        {
            QueueEventAfterAction(() => { ChangeState(E1_State.Roaming); });

            return;
        }
        else if (playerDistance <= ATTACK_SPOT_RANGE)
        {
            QueueEventAfterAction(() => { ChangeState(E1_State.Attacking); });

            return;
        }

        if (!performingAction)
        {
            StartAction(a_pursue);
        }

        enrageValue += Time.deltaTime * 2f;
    }

    private void AttackStart()
    {

    }

    private void AttackUpdate()
    {
        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance > ATTACK_STAY_RANGE)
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
