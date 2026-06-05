using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
#if UNITY_EDITOR
using UnityEditor.Experimental.GraphView;
#endif
using static UnityEngine.ParticleSystem;
using static UnityEngine.Rendering.DebugUI;
using Unity.VisualScripting;

public enum E1_State
{
    Roaming,
    Pursuing,
    Attacking
}

public class E1_Troll : Enemy<E1_State>
{
    private const float PURSUE_SPOT_RANGE = 7.5f;
    private const float PURSUE_STAY_RANGE = 9f;

    private const float ATTACK_SPOT_RANGE = 2f;
    private const float ATTACK_INIT_RANGE = 4f;
    private const float ATTACK_STAY_RANGE = 5f;

    private const float ENRAGED_PURSUE_STAY_RANGE = 12f;

    private const float ROAM_SPEED = 2.5f;
    private const float PURSUE_SPEED = 5f;

    private const float ENRAGED_PURSUE_SPEED = 7.5f;

    private float attackSpeedMultiplier = 1f;
    private const float ENRAGED_ATTACK_SPEED_MULTIPLIER = 1.5f;
    private const float REGULAR_ATTACK_SPEED_MULTIPLIER = 1f;

    private float enrageValue = 0f;
    private const float ENRAGE_MAX_VALUE = 10f;
    private float enragedTimer = 0f;
    private bool isEnraged = false;

    private float kickDirtCooldown = 0f;

    private bool doneAttack1 = false;
    private bool doneLunge = false;

    private bool takingKnockback = false;

    private Coroutine groundWalkRoutine;

    public bool staticEnemy = false;

    [HideInInspector] public int faceDirection = 1;

    private BoxCollider homeCollider = null;
    private Transform[] roamingNodes;
    private Transform currentRoamingNode;

    private Animator ac;

    // Actions:
    private EnemyAction a_roam;

    private EnemyAction a_pursue;
    private EnemyAction a_pursueKickDirt;

    private EnemyAction a_attack1;
    private EnemyAction a_attack2;
    private EnemyAction a_attackLunge;

    private EnemyAction a_knockback;

    bool registered = false;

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

        a_attack2 = new EnemyAction(this);
        a_attack2.action = A_ATTACK2;

        a_attackLunge = new EnemyAction(this);
        a_attackLunge.action = A_ATTACK_LUNGE;

        a_knockback = new EnemyAction(this);
        a_knockback.action = A_KNOCKBACK;
    }

    private IEnumerator A_ROAM()
    {
        bool skipWalk = false;

        int random = Random.Range(0, roamingNodes.Length);
        if (roamingNodes[random] == currentRoamingNode)
            skipWalk = true;

        if (!skipWalk)
        {
            FoundPath path = g.path_finding.FindPathToPoint(roamingNodes[random].position, transform.position, false, 3f, 10, enemyHeight);

            if (!path.foundTarget)
            {
                homeCollider = null;
                yield break;
            }

            for (int i = 0; i < path.pathNodes.Count; i++)
            {
                yield return WalkToGroundNode(path.pathNodes[i], ROAM_SPEED);
            }
        }
        else
        {
            FlipX(!HasFlippedX());
        }

        float waitTime = Random.Range(2f, 4f);

        yield return new WaitForSeconds(waitTime);
    }

    private IEnumerator A_PURSUE()
    {
        FoundPath path = g.path_finding.FindPathToPoint(g.player.transform.position, transform.position, false, 3f, 2, enemyHeight);

        if (path.pathNodes.Count < 2)
            yield break;

        ac.Play("Run");

        yield return WalkToGroundNode(path.pathNodes[1], isEnraged ? ENRAGED_PURSUE_SPEED : PURSUE_SPEED);
    }

    private IEnumerator A_PURSUE_KICK_DIRT()
    {
        kickDirtCooldown = 5f;

        if (g.math.AToB(transform.position, g.player.transform.position).normalized.x > 0)
            FlipX(true);
        else
            FlipX(false);

        if (HasFlippedX())
            faceDirection = 1;
        else
            faceDirection = -1;

        yield return new WaitForSeconds(0.25f);

        Vector3 dirtPos = footPosition.position + new Vector3(faceDirection, 0);

        g.particle_manager.PlayParticleSystem(Particle.E1_KickDirt, dirtPos, Quaternion.Euler(-30, 90 * faceDirection, 0));

        BoxCollider hitbox = g.hitbox_manager.SpawnBoxHitbox(
            HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(10, 1f, true, faceDirection == 1 ? Vector2.right : Vector2.left),
            dirtPos,
            Quaternion.Euler(0, 0, (faceDirection * 30) + 90),
            new Vector3(1, 1, 1),
            0.5f,
            null,
            true);

        Vector3 hitboxMoveDir = g.math.ConvertZRotDegToDirection((-60 * faceDirection) + 90);
        hitbox.transform.DOMove(dirtPos + (hitboxMoveDir * 5f), 0.5f).SetEase(Ease.Linear);
        hitbox.transform.DOScaleX(4f, 0.5f).SetEase(Ease.Linear);

        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator A_ATTACK1()
    {
        if (g.math.AToB(transform.position, g.player.transform.position).normalized.x > 0)
            FlipX(true);
        else
            FlipX(false);

        if (HasFlippedX())
            faceDirection = 1;
        else
            faceDirection = -1;

        Vector3 dir = faceDirection == 1 ? Vector3.right : Vector3.left;

        yield return new WaitForSeconds(0.25f / attackSpeedMultiplier);

        PathNode node = g.path_finding.GroundNodeClosestToPoint(footPosition.position + (dir), 1f, new PathNode[1] { currentNode });

        if (node != null)
        {
            if (groundWalkRoutine != null)
                StopCoroutine(groundWalkRoutine);

            groundWalkRoutine = StartCoroutine(WalkToGroundNode(node, 15f * attackSpeedMultiplier));
        }

        ac.Play("Attack", 0, 0f);

        yield return new WaitForSeconds(0.375f / attackSpeedMultiplier);

        g.sound_manager.PlaySFX(SFX.GroundAttack, false, 1f, 1f, transform.position, 20f);

        BoxCollider hitbox = g.hitbox_manager.SpawnBoxHitbox(
            HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(8, 0, true, dir),
            transform.position + (dir * 0.5f) + new Vector3(0, 0.2f),
            Quaternion.Euler(0, 0, 0),
            new Vector3(1f, 0.5f, 1),
            0.1f,
            gameObject,
            false);

        yield return new WaitForSeconds(0.25f / attackSpeedMultiplier);

        doneAttack1 = true;
    }

    private IEnumerator A_ATTACK2()
    {
        if (g.math.AToB(transform.position, g.player.transform.position).normalized.x > 0)
            FlipX(true);
        else
            FlipX(false);

        if (HasFlippedX())
            faceDirection = 1;
        else
            faceDirection = -1;

        Vector3 dir = faceDirection == 1 ? Vector3.right : Vector3.left;

        yield return new WaitForSeconds(0.2f / attackSpeedMultiplier);

        PathNode node = g.path_finding.GroundNodeClosestToPoint(footPosition.position + (dir), 1f, new PathNode[1] { currentNode });

        if (node != null)
        {
            if (groundWalkRoutine != null)
                StopCoroutine(groundWalkRoutine);

            groundWalkRoutine = StartCoroutine(WalkToGroundNode(node, 15f * attackSpeedMultiplier));
        }

        ac.Play("Attack", 0, 0f);

        yield return new WaitForSeconds(0.375f / attackSpeedMultiplier);

        g.sound_manager.PlaySFX(SFX.GroundAttack, false, 1f, 1f, transform.position, 20f);

        BoxCollider hitbox = g.hitbox_manager.SpawnBoxHitbox(
            HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(10, 0, true, dir),
            transform.position + (dir * 0.5f) + new Vector3(0, 0.2f),
            Quaternion.Euler(0, 0, 0),
            new Vector3(1f, 0.5f, 1),
            0.1f,
            gameObject,
            false);

        yield return new WaitForSeconds(1f);

        doneAttack1 = false;
        doneLunge = false;
    }

    private IEnumerator A_ATTACK_LUNGE()
    {
        doneLunge = true;

        if (g.math.AToB(transform.position, g.player.transform.position).normalized.x > 0)
            FlipX(true);
        else
            FlipX(false);

        if (HasFlippedX())
            faceDirection = 1;
        else
            faceDirection = -1;

        Vector3 dir = faceDirection == 1 ? Vector3.right : Vector3.left;

        PathNode jumpNode = g.path_finding.GroundNodeClosestToPoint(footPosition.position + (dir * 3.75f), 2f);

        if (jumpNode == null)
        {
            yield break;
        }

        ac.Play("AttackR", 0, 0f);

        yield return new WaitForSeconds(0.3f / attackSpeedMultiplier);

        transform.DOJump(jumpNode.position + new Vector2(0, enemyHeight / 2f), 1f, 1, 0.5f / attackSpeedMultiplier).SetEase(Ease.Linear).SetId(actionTweenID);

        g.hitbox_manager.SpawnBoxHitbox(HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(10, 0, true, dir),
            transform.position,
            Quaternion.Euler(0, 0, 0),
            new Vector3(0.72f, 1.63f, 0.2f),
            0.5f / attackSpeedMultiplier,
            gameObject,
            false);

        yield return new WaitForSeconds(0.5f);
    }

    private IEnumerator A_KNOCKBACK()
    {
        Vector2 knockbackDir = Vector2.right;
        if (g.player.transform.position.x > transform.position.x)
            knockbackDir = Vector2.left;

        rb.linearVelocity = Vector3.zero;
        rb.useGravity = false;

        if (groundWalkRoutine != null)
            StopCoroutine(groundWalkRoutine);

        ac.Play("Stun");

        yield return GroundEnemyKnockback(knockbackDir);

        rb.useGravity = true;
    }

    public override void OnSpawn()
    {
        ac = meshObject.transform.GetChild(0).GetComponent<Animator>();
    }

    private void OnEnrage()
    {
        enragedTimer = 10f;
        enrageValue = 0;
    }

    private void FindHome()
    {
        RaycastHit hit;

        if (!Physics.Raycast(footPosition.position, Vector3.down, out hit, 0.2f, g.groundLayer)
            && !Physics.Raycast(footPosition.position, Vector3.down, out hit, 0.2f, g.foregroundLayer))
            return;

        BoxCollider hitCollider = hit.collider.GetComponent<BoxCollider>();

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
        }
    }

    public override void OnUpdate()
    {
        ac.speed = attackSpeedMultiplier;

        if (homeCollider == null)
        {
            FindHome();
        }

        if (HasFlippedX())
            faceDirection = 1;
        else
            faceDirection = -1;

        if (enrageValue >= ENRAGE_MAX_VALUE)
        {
            OnEnrage();
        }

        /*
        if (enragedTimer > 0f)
        {
            enragedTimer -= Time.deltaTime;
            isEnraged = true;
            //spriteRenderer.color = Color.red;
        }
        else
        {
            isEnraged = false;
            //spriteRenderer.color = Color.white;
        }

        if (kickDirtCooldown > 0f)
            kickDirtCooldown -= Time.deltaTime;
        */
    }

    public override void OnFixedUpdate()
    {
        CheckPlayerCollision();
    }

    private void CheckPlayerCollision()
    {
        CapsuleCollider enemyCollider = (CapsuleCollider)playerBlocker;
        float halfHeight = (enemyCollider.height / 2f) - enemyCollider.radius;
        Vector3 capsuleCenter = transform.position + enemyCollider.center;
        Vector3 point0 = capsuleCenter + Vector3.up * halfHeight;
        Vector3 point1 = capsuleCenter - Vector3.up * halfHeight;

        Collider[] hits = Physics.OverlapCapsule(point0, point1, enemyCollider.radius, LayerMask.GetMask("Player"));

        foreach(Collider hit in hits)
        {
            Vector3 pushDir = (capsuleCenter - hit.ClosestPoint(capsuleCenter));
            pushDir.y = 0;
            pushDir.Normalize();

            float velocityToPlayer = Vector3.Dot(rb.linearVelocity, -pushDir);
            if (velocityToPlayer > 0)
            {
                rb.linearVelocity -= -pushDir * velocityToPlayer;
            }

            float overlapDepth = Vector3.Distance(capsuleCenter, hit.ClosestPoint(capsuleCenter));

            rb.MovePosition(transform.position + pushDir * overlapDepth);
        }
    }

    private void RoamStart()
    {
        Debug.Log("roam start");

        if (lastState == E1_State.Pursuing || lastState == E1_State.Attacking)
        {
            if (registered)
            {
                g.combat_tracker.UnregisterEnemy(this);
                registered = false;
            }
        }

        if (isEnraged)
        {
            enragedTimer = 0f;
        }

        ac.Play("Walk");
    }

    private void RoamUpdate()
    {
        if (staticEnemy)
            return;

        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance <= PURSUE_SPOT_RANGE)
        {
            ChangeState(E1_State.Pursuing);

            if (performingAction && !takingKnockback)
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
        if (groundWalkRoutine != null)
            StopCoroutine(groundWalkRoutine);

        if (!registered)
        {
            g.combat_tracker.RegisterEnemy(this);
            registered = true;
        }

        ac.Play("Run");
    }

    private void PursueUpdate()
    {
        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance > (isEnraged ? ENRAGED_PURSUE_STAY_RANGE : PURSUE_STAY_RANGE) && !takingKnockback)
        {
            QueueEventAfterAction(() => { ChangeState(E1_State.Roaming); });

            return;
        }
        else if (playerDistance <= ATTACK_SPOT_RANGE && !takingKnockback)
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
        doneAttack1 = false;
        doneLunge = false;
    }

    private void AttackUpdate()
    {
        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance > ATTACK_STAY_RANGE && !takingKnockback)
        {
            QueueEventAfterAction(() => { ChangeState(E1_State.Pursuing); });

            return;
        }

        attackSpeedMultiplier = isEnraged ? ENRAGED_ATTACK_SPEED_MULTIPLIER : REGULAR_ATTACK_SPEED_MULTIPLIER;

        if (!performingAction)
        {
            if (playerDistance > ATTACK_INIT_RANGE)
            {
                StartAction(a_pursue);
            }
            else if (!doneAttack1)
            {
                StartAction(a_attack1);
            }
            else if (!doneLunge && Random.Range(0, 2) == 0)
            {
                StartAction(a_attackLunge);
            }
            else
            {
                StartAction(a_attack2);
            }
        }
    }

    public override void OnHurt(int damage)
    {
        g.particle_manager.PlayParticleSystem(Particle.E1_TakeDamage, transform.position, transform.rotation);
        g.player_stateManager.hitStun += 0.05f;
        g.sound_manager.PlaySFX(SFX.GroundHit, false, 1f, 1f, transform.position, 20f);

        iFrames = 0.25f;

        StartAction(a_knockback);
    }

    public override IEnumerator OnDeath()
    {
        g.particle_manager.PlayParticleSystem(Particle.E1_LethalDamage, transform.position, transform.rotation);
        g.player_stateManager.hitStun += 0.1f;
        g.sound_manager.PlaySFX(SFX.GroundDeath, false, 1f, 1f, transform.position, 20f);
        g.combat_tracker.UnregisterEnemy(this);

        for (int i = 0; i < 20; i++)
        {
            g.player_stateManager.SpawnHealthPickup(transform.position, g.math.RandomDir());
        }
        g.sound_manager.PlaySFX(SFX.HealthPickup, false, 1f, 1f);
        yield return null;
    }
}
