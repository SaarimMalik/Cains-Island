using DG.Tweening;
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

    private float attackDelayTimer = 0f;

    private float throwBoneDelayTimer = 0f;

    bool registered = false;

    public bool staticEnemy = false;

    private Animator ac;

    // Actions:
    EnemyAction a_roam;

    EnemyAction a_pursue;
    EnemyAction a_throwBone;

    EnemyAction a_attack;

    SoundEffect wingsSound;
    Coroutine idleSoundRoutine;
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
        ac.Play("Idle");

        bool skipWalk = false;

        int random = Random.Range(0, roamingNodes.Length);
        if (roamingNodes[random] == currentRoamingNode)
            skipWalk = true;

        if (!skipWalk)
        {
            FoundPath path = g.path_finding.FindPathToPoint(roamingNodes[random].position, transform.position, true, 3f, 10, enemyHeight);

            if (!path.foundTarget)
            {
                roamingNodes = null;
                yield break;
            }

            yield return FlyThroughPath(path, ROAM_SPEED, true);
        }
        else
        {
            FlipX(!HasFlippedX());
        }

        float waitTime = Random.Range(0.5f, 0.85f);

        yield return new WaitForSeconds(waitTime);
    }

    private IEnumerator A_PURSUE()
    {
        ac.Play("Idle");

        Vector2 toPlayer = g.math.AToB(transform.position, g.player.transform.position).normalized;
        if (toPlayer.x < 0)
        {
            FlipX(false);
            faceDirection = -1;
        }
        else
        {
            FlipX(true);
            faceDirection = 1;
        }

        FoundPath path = g.path_finding.FindPathToPoint(g.player.transform.position + new Vector3(0, 5f), transform.position, true, 4f, 2, enemyHeight);

        if (path == null)
            yield break;

        if (path.pathNodes.Count < 2)
            yield break;

        yield return FlyThroughPath(path, PURSUE_SPEED, false);
    }

    private IEnumerator A_THROW_BONE()
    {
        rb.linearVelocity = Vector3.zero;
        throwBoneDelayTimer = 5f;

        FacePlayer();

        ac.Play("Attack");

        yield return new WaitForSeconds(0.21f);

        GameObject bone = Instantiate(g.combat_tracker.enemy2BonePrefab, transform.position, Quaternion.identity);
        Rigidbody boneRB = bone.GetComponent<Rigidbody>();

        Vector3 dir = g.math.AToB(transform.position, g.player.transform.position).normalized;
        dir += Vector3.up;
        dir.Normalize();

        float xDistanceMagnitude = g.math.CapFloat(Mathf.Abs(g.math.AToB(transform.position, g.player.transform.position).x), 1f, 100f);

        boneRB.AddForce(dir * 105f * xDistanceMagnitude, ForceMode.Force);

        yield return new WaitForSeconds(0.49f);
    }

    private IEnumerator A_ATTACK()
    {
        ac.Play("Swoop1");

        float chargeTimer = 0.5f;
        float startChargeTime = chargeTimer;

        while (chargeTimer > 0)
        {
            float t = 1f - (chargeTimer / startChargeTime);

            float ease = Mathf.Pow(t, 3f);

            Vector2 oppositeDir = g.math.AToB(g.player.transform.position, transform.position).normalized;

            Vector3 vel = rb.linearVelocity;

            float speed = Mathf.Lerp(0f, 5f, ease);
            Vector2 targetVel = oppositeDir * speed;

            vel = Vector3.MoveTowards(vel, targetVel, 80f * Time.fixedDeltaTime);
            rb.linearVelocity = vel;

            if (-oppositeDir.x < 0)
            {
                FlipX(false);
            }
            else
            {
                FlipX(true);
            }

            yield return new WaitForFixedUpdate();
            chargeTimer -= Time.fixedDeltaTime;

            //Debug.Log(chargeTimer);
        }

        g.sound_manager.PlaySFX(SFX.FlyingAttack, false, 1f, 1f, transform.position, 20f);
        Vector2 target = g.player.transform.position;
        Vector2 dir = g.math.AToB(transform.position, g.player.transform.position).normalized;

        float maxTimer = 1f;
        float startMaxTimer = maxTimer;

        BoxCollider hitbox = g.hitbox_manager.SpawnBoxHitbox(HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(8, 0, true, dir),
            transform.position,
            Quaternion.Euler(0, 0, 0),
            new Vector3(0.75f, 1.25f, 0.2f),
            1f,
            gameObject,
            false);

        ac.Play("Swoop2");
        bool playedSwoop3 = false;

        while (Vector3.Distance(transform.position, target) > 0.25f && maxTimer > 0)
        {
            float t = 1f - (maxTimer / startMaxTimer);

            float ease = 1f - Mathf.Pow(1f - t, 3f);

            Vector3 vel = rb.linearVelocity;

            float speed = Mathf.Lerp(0f, 20f, ease);
            Vector2 targetVel = dir * speed;

            vel = Vector3.MoveTowards(vel, targetVel, 80f * Time.fixedDeltaTime);
            rb.linearVelocity = vel;

            if (!playedSwoop3 && maxTimer <= 0.5f)
            {
                playedSwoop3 = true;
                ac.Play("Swoop3");
            }

            yield return new WaitForFixedUpdate();
            maxTimer -= Time.fixedDeltaTime;
        }

        if (hitbox != null)
            Destroy(hitbox.gameObject);

        attackDelayTimer = 1f;
    }

    public override void OnSpawn()
    {
        ac = GetComponent<Animator>();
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

                PathNode node = g.path_finding.AirNodeClosestToPoint(new Vector2(startX + j, startY - i), 2f);

                if (!g.ArrayContainsObject(nodes.ToArray(), node))
                {
                    nodes.Add(node);
                }
            }
        }

        if (nodes.Count > 1)
            roamingNodes = nodes.ToArray();
    }

    private void FacePlayer(bool inverted = false)
    {
        if (g.math.AToB(transform.position, g.player.transform.position).normalized.x > 0)
            FlipX(!inverted);
        else
            FlipX(inverted);

        if (HasFlippedX())
            faceDirection = inverted ? -1 : 1;
        else
            faceDirection = inverted ? 1 : -1;
    }

    public override void OnUpdate()
    {
        if (state == E2_State.Roaming)
            sinTimer += Time.deltaTime;

        if (throwBoneDelayTimer > 0)
            throwBoneDelayTimer -= Time.deltaTime;

        if (roamingNodes == null)
        {
            FindHome();
        }

        if (HasFlippedX())
            faceDirection = 1;
        else
            faceDirection = -1;

        meshObject.transform.localPosition = new Vector3(0, 0.2f * Mathf.Sin(sinTimer * 3f));
    }

    private void RoamStart()
    {
        rb.linearVelocity = Vector3.zero;

        wingsSound = g.sound_manager.PlaySFX(SFX.Wings, true, 1f, 1f, transform.position, 20f);
            idleSoundRoutine = StartCoroutine(IdleSound());

        pathfinding = false;

        if (lastState == E2_State.Pursuing || lastState == E2_State.Attacking)
        {
            if (registered)
            {
                g.combat_tracker.UnregisterEnemy(this);
                registered = false;
            }
        }
    }

    private IEnumerator IdleSound()
    {
        while(true)
        {
            yield return new WaitForSeconds(Random.Range(1.5f, 5f));
            g.sound_manager.PlaySFX(SFX.FlyingIdle, false, 1f, 1f, transform.position, 20f);
        }
    }

    private void RoamUpdate()
    {
        if (staticEnemy)
            return;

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
        if(idleSoundRoutine != null)
            StopCoroutine(idleSoundRoutine);
        if (!registered)
        {
            g.combat_tracker.RegisterEnemy(this);
            registered = true;
        }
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

            return;
        }

        if (!performingAction)
        {
            if (Random.Range(0, 3) == 0 && throwBoneDelayTimer <= 0)
            {
                StartAction(a_throwBone);
            }
            else
            {
                StartAction(a_pursue);
            }
        }
    }

    private void AttackStart()
    {
        //rb.linearVelocity = Vector3.zero;

        pathfinding = false;
    }

    private void AttackUpdate()
    {
        /*if (!performingAction)
            rb.linearVelocity = Vector3.zero;*/

        if (attackDelayTimer > 0)
            attackDelayTimer -= Time.deltaTime;

        float playerDistance = Vector2.Distance(g.player.transform.position, transform.position);

        if (playerDistance > ATTACK_STAY_RANGE)
        {
            QueueEventAfterAction(() => { ChangeState(E2_State.Pursuing); });

            return;
        }

        if (!performingAction)
        {
            if (playerDistance > ATTACK_INIT_RANGE || g.player.transform.position.y - 4f > transform.position.y || attackDelayTimer > 0)
            {
                if (Random.Range(0, 3) == 0 && throwBoneDelayTimer <= 0)
                {
                    StartAction(a_throwBone);
                }
                else
                {
                    StartAction(a_pursue);
                }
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
        g.particle_manager.PlayParticleSystem(Particle.E1_TakeDamage, transform.position, transform.rotation);
        g.player_stateManager.hitStun += 0.05f;

        //Randomly play one of the two hit sounds
        int rand = Random.Range(0, 2);
        if(rand == 0)
        {
            g.sound_manager.PlaySFX(SFX.FlyingHit, false, 1f, 1f, transform.position, 20f);
        }
        else
        {
            g.sound_manager.PlaySFX(SFX.FlyingHit2, false, 1f, 1f, transform.position, 20f);
        }

            iFrames = 0.25f;

        rb.AddForce(Vector3.up * 500f);
    }

    public override IEnumerator OnDeath()
    {
        g.particle_manager.PlayParticleSystem(Particle.E1_LethalDamage, transform.position, transform.rotation);
        g.player_stateManager.hitStun += 0.1f;
        wingsSound.audioSource.Stop();
        if(idleSoundRoutine != null)
            StopCoroutine(idleSoundRoutine);
        g.combat_tracker.UnregisterEnemy(this);

        for (int i = 0; i < 15; i++)
        {
            g.player_stateManager.SpawnHealthPickup(transform.position, g.math.RandomDir());
        }
        g.sound_manager.PlaySFX(SFX.HealthPickup, false, 1f, 1f);
        yield return null;
    }
}
