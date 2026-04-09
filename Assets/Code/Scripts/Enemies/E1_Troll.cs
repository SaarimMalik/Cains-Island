using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEditor.Experimental.GraphView;
using static UnityEngine.ParticleSystem;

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

    private const float ENRAGED_PURSUE_STAY_RANGE = 12f;

    private const float ROAM_SPEED = 2.5f;
    private const float PURSUE_SPEED = 5f;

    private const float ENRAGED_PURSUE_SPEED = 7.5f;

    private float enrageValue = 0f;
    private const float ENRAGE_MAX_VALUE = 10f;
    private float enragedTimer = 0f;
    private bool isEnraged = false;

    private float kickDirtCooldown = 0f;

    private bool doneAttack1 = false;
    private bool doneLunge = false;

    [HideInInspector] public int faceDirection = 1;

    private Transform footPosition;

    private MeshCollider homeCollider = null;
    private Transform[] roamingNodes;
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

        a_attack1 = new EnemyAction(this);
        a_attack1.action = A_ATTACK1;
    }

    private IEnumerator A_ROAM()
    {
        bool skipWalk = false;

        int random = Random.Range(0, roamingNodes.Length);
        if (roamingNodes[random] == currentRoamingNode)
            skipWalk = true;

        if (!skipWalk)
        {
            FoundPath path = FindPathToPoint(roamingNodes[random].position, false, 3f, 10);

            if (!path.foundTarget)
            {
                homeCollider = null;
                yield break;
            }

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
        FoundPath path = FindPathToPoint(g.player.transform.position, false, 3f, 2);

        if (path.pathNodes.Count == 0)
            yield break;

        yield return WalkToGroundNode(path.pathNodes[0], footPosition, isEnraged ? ENRAGED_PURSUE_SPEED : PURSUE_SPEED);
    }

    private IEnumerator A_PURSUE_KICK_DIRT()
    {
        kickDirtCooldown = 5f;

        if (g.math.AToB(transform.position, g.player.transform.position).normalized.x > 0)
            spriteRenderer.flipX = true;
        else
            spriteRenderer.flipX = false;

        if (spriteRenderer.flipX)
            faceDirection = 1;
        else
            faceDirection = -1;

        yield return new WaitForSeconds(0.25f);

        Vector3 dirtPos = footPosition.position + new Vector3(faceDirection, 0);

        g.particle_manager.PlayParticleSystem(Particle.E1_KickDirt, dirtPos, Quaternion.Euler(-40, 90 * faceDirection, 0));

        BoxCollider hitbox = g.hitbox_manager.SpawnBoxHitbox(
            HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(20, 1f, true, faceDirection == 1 ? Vector2.right : Vector2.left),
            dirtPos,
            Quaternion.Euler(0, 0, (faceDirection * 40) + 90),
            new Vector3(1, 1, 1),
            0.5f);

        Vector3 hitboxMoveDir = g.math.ConvertZRotDegToDirection((-40 * faceDirection) + 90);
        hitbox.transform.DOMove(dirtPos + (hitboxMoveDir * 5f), 0.5f).SetEase(Ease.Linear);
        hitbox.transform.DOScaleX(4f, 0.5f).SetEase(Ease.Linear);

        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator A_ATTACK1()
    {
        if (g.math.AToB(transform.position, g.player.transform.position).normalized.x > 0)
            spriteRenderer.flipX = true;
        else
            spriteRenderer.flipX = false;

        if (spriteRenderer.flipX)
            faceDirection = 1;
        else
            faceDirection = -1;

        Vector3 dir = faceDirection == 1 ? Vector3.right : Vector3.left;

        yield return new WaitForSeconds(0.5f);

        g.hitbox_manager.SpawnBoxHitbox(
            HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(20, 0, true, dir),
            transform.position + (dir * 1f),
            Quaternion.Euler(0, 0, 0),
            new Vector3(2, 2, 1),
            0.1f);

        yield return new WaitForSeconds(0.3f);

        doneAttack1 = true;
    }

    public override void OnSpawn()
    {
        footPosition = transform.GetChild(2);
    }

    private void OnEnrage()
    {
        enragedTimer = 10f;
        enrageValue = 0;
    }

    private void FindHome()
    {
        RaycastHit hit;

        if (!Physics.Raycast(footPosition.position, Vector3.down, out hit, 0.2f, g.groundLayer))
            return;

        MeshCollider hitCollider = hit.collider.GetComponent<MeshCollider>();

        if (hitCollider == null)
            return;

        Transform[] colliderChildren = hitCollider.GetComponentsInChildren<Transform>();
        List<Transform> nodesFound = new List<Transform>();

        foreach (Transform t in colliderChildren)
        {
            if (t.CompareTag("Node"))
            {
                nodesFound.Add(t);
            }
        }

        if (nodesFound.Count > 1)
        {
            roamingNodes = nodesFound.ToArray();
            homeCollider = hitCollider;

            Debug.Log(roamingNodes.Length);
        }
    }

    public override void OnUpdate()
    {
        if (homeCollider == null)
        {
            FindHome();
        }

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

        if (kickDirtCooldown > 0f)
            kickDirtCooldown -= Time.deltaTime;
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

        if (!performingAction && homeCollider != null)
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

        if (playerDistance > (isEnraged ? ENRAGED_PURSUE_STAY_RANGE : PURSUE_STAY_RANGE))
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
            if (isEnraged && Random.Range(0, 2) == 0 && kickDirtCooldown <= 0f)
            {
                StartAction(a_pursueKickDirt);
            }
            else
            {
                StartAction(a_pursue);
            }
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
