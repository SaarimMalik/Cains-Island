using DG.Tweening;
using System.Collections;
using System.Linq;
using Unity.Cinemachine;

#if UNITY_EDITOR
using UnityEditor.Animations;
#endif
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public enum E3_State
{
    Scream,
    Reposition,
    Attack,
    Dead
}

public class E3_Boss : Enemy<E3_State>
{
    public int shields = 3;

    private float groundSlamCooldown = 0f;
    private float rushCooldown = 0f;

    private bool shieldVulnerable = false;
    private bool updateHealthbar = false;
    private bool shielded = false;

    private const float ATTACK_SPOT_RANGE = 9f;
    private const float ATTACK_STAY_RANGE = 9f;

    private const float WALK_SPEED = 7.5f;
    private const float RUSH_SPEED = 20f;
    private const float ATTACK_MOVE_SPEED = 10f;

    private const float JUMP_Y = 29.28f;
    private const float GROUND_Y = 19.9f;

    private const float LEFTMOST_X = 78.22348f;
    private const float RIGHTMOST_X = 116.19f;

    private bool doneHeavy = false;

    private bool rushing = false;
    private float rushingSinCounterMovementTimer = 0f;
    [SerializeField] private Transform meshChildObject;

    [SerializeField] private GameObject thingObject;
    [SerializeField] private ParticleSystem[] thingParticles;

    private int faceDirection = -1;

    [SerializeField] private Animator ac;

    [SerializeField] private ParticleSystem canBreakShieldParticle;

    [SerializeField] private Transform[] edgeNodePositions;
    private PathNode[] edgeNodes;

    [Header("Intro sequence:")]
    [SerializeField] private Transform landPos;
    [SerializeField] private GameObject bgTroll;
    [SerializeField] private CinemachineImpulseSource is_quarterSecond;
    [SerializeField] private CinemachineImpulseSource is_halfSecond;
    [SerializeField] private CinemachineImpulseSource is_second;
    [SerializeField] private CinemachineImpulseSource is_3seconds;
    [SerializeField] private Light[] spotLights;
    private float[] targetIntensities;

    // Actions:
    private EnemyAction a_scream;

    private EnemyAction a_reposition;
    private EnemyAction a_groundSlam;
    private EnemyAction a_rush;

    private EnemyAction a_heavyPunch;
    private EnemyAction a_attackString;
    private EnemyAction a_retreat;
    [SerializeField] private GameObject EarthQuake;

    public override void DefineStatesAndActions()
    {
        // States:
        stateStart = new UnityAction[4];
        stateUpdate = new UnityAction[4];

        stateStart[(int)E3_State.Scream] = ScreamStart;
        stateStart[(int)E3_State.Reposition] = RepositionStart;
        stateStart[(int)E3_State.Attack] = AttackStart;
        stateStart[(int)E3_State.Dead] = DeadStart;

        stateUpdate[(int)E3_State.Scream] = ScreamUpdate;
        stateUpdate[(int)E3_State.Reposition] = RepositionUpdate;
        stateUpdate[(int)E3_State.Attack] = AttackUpdate;
        stateUpdate[(int)E3_State.Dead] = DeadUpdate;

        // Actions:
        a_scream = new EnemyAction(this);
        a_scream.action = A_SCREAM;

        a_reposition = new EnemyAction(this);
        a_reposition.action = A_REPOSITION;

        a_groundSlam = new EnemyAction(this);
        a_groundSlam.action = A_GROUND_SLAM;

        a_rush = new EnemyAction(this);
        a_rush.action = A_RUSH;

        a_heavyPunch = new EnemyAction(this);
        a_heavyPunch.action = A_HEAVY_PUNCH;

        a_attackString = new EnemyAction(this);
        a_attackString.action = A_ATTACK_STRING;

        a_retreat = new EnemyAction(this);
        a_retreat.action = A_RETREAT;
    }

    private IEnumerator PanInSpotLights()
    {
        float timeElapsed = 0f;

        while (timeElapsed < 16.2f)
        {
            float t = timeElapsed / 16.2f;

            for (int i = 0; i < spotLights.Length; i++)
            {
                float baseIntensity = Mathf.Lerp(0f, targetIntensities[i], t);
                Light light = spotLights[i];

                float flickerStrength = 0f;//Mathf.Lerp(50f, 400f, t);

                float blink = 1f;//Mathf.Sin(Time.time * 0.5f + light.GetInstanceID()) * 0.5f + 0.5f;

                float noise = 1f;//Mathf.PerlinNoise(light.GetInstanceID(), Time.time * 4f);

                float flicker = blink * noise * flickerStrength;

                light.intensity = baseIntensity + flicker;
            }

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        foreach (Light light in spotLights)
            light.intensity = 0f;
    }

    private IEnumerator FadeStep(int fadeOutIndex, int fullIndex, int fadeInIndex, float duration)
    {
        float timeElapsed = 0f;

        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;

            if (fadeOutIndex >= 0)
                spotLights[fadeOutIndex].intensity = Mathf.Lerp(targetIntensities[fadeOutIndex], 0f, t);

            if (fullIndex >= 0)
                spotLights[fullIndex].intensity = targetIntensities[fullIndex];

            if (fadeInIndex >= 0)
                spotLights[fadeInIndex].intensity = Mathf.Lerp(0f, targetIntensities[fadeInIndex], t);

            timeElapsed += Time.deltaTime;
            yield return null;
        }

        if (fadeOutIndex >= 0)
            spotLights[fadeOutIndex].intensity = 0f;

        if (fullIndex >= 0)
            spotLights[fullIndex].intensity = targetIntensities[fullIndex];

        if (fadeInIndex >= 0)
            spotLights[fadeInIndex].intensity = targetIntensities[fadeInIndex];
    }

    private IEnumerator LightsLoop()
    {
        float fadeDuration = 1.5f;
        int count = spotLights.Length - 1;

        if (count == 0)
            yield break;

        for (int i = 0; i < count; i++)
            spotLights[i].intensity = 0f;

        if (count == 1)
        {
            while (true)
            {
                yield return FadeStep(-1, -1, 0, fadeDuration);
                yield return FadeStep(0, -1, -1, fadeDuration);
            }
        }

        yield return FadeStep(-1, -1, 0, fadeDuration);

        if (count > 1)
            yield return FadeStep(-1, 0, 1, fadeDuration);

        int step = 2;

        while (true)
        {
            int fadeOutIndex = (step - 2) % count;
            int fullIndex = (step - 1) % count;
            int fadeInIndex = step % count;

            yield return FadeStep(fadeOutIndex, fullIndex, fadeInIndex, fadeDuration);
            step++;
        }
    }

    private IEnumerator A_SCREAM()
    {
        if (g.hasSeenBossIntro)
            bgTroll.SetActive(false);

        targetIntensities = new float[spotLights.Length];
        for (int i = 0; i < targetIntensities.Length; i++)
        {
            targetIntensities[i] = spotLights[i].intensity;
            spotLights[i].intensity = 0f;
        }

        while (Vector3.Distance(g.player.transform.position, transform.position) > 25f)
            yield return null;

        g.sound_manager.StopMusic(1f);

        if (!g.hasSeenBossIntro)
        {
            g.player_inputHandler.inputDisabled = true;

            g.sound_manager.PlaySFX(SFX.TrollIntro, false, 0.5f, 1f);

            yield return new WaitForSeconds(2f);

            StartCoroutine(PanInSpotLights());

            ParticleSystem lightParticles = g.particle_manager.PlayParticleSystem(Particle.Troll_LightUp, new Vector3(102.01f, 15.39f, 9.58f), Quaternion.Euler(-90f, 0, 0));
            var e = lightParticles.emission;
            e.rateOverTime = 0;
            DOTween.To(() => lightParticles.emission.rateOverTime.constant,
                x =>
                {
                    var emission = lightParticles.emission;
                    emission.rateOverTime = x;
                },
                30f,
                16.2f);

            yield return new WaitForSeconds(16.2f);

            is_halfSecond.GenerateImpulseWithForce(0.2f);
            bgTroll.SetActive(false);

            g.particle_manager.PlayParticleSystem(Particle.Troll_StoneWither, new Vector3(103.1f, 19.18f, 9.8f), Quaternion.Euler(90, 0, 0));

            g.particle_manager.PlayParticleSystem(Particle.Troll_SmokeWither, new Vector3(103.1f, 19.18f, 9.8f), Quaternion.Euler(90, 0, 0));

            yield return new WaitForSeconds(4.3f);

            ac.Play("Attack2");
            yield return new WaitForSeconds(0.3f);

            transform.DOMove(landPos.position + new Vector3(0, enemyHeight / 2f), 0.3f).SetEase(Ease.Linear);

            yield return new WaitForSeconds(0.3f);

            is_halfSecond.GenerateImpulseWithForce(1f);

            g.particle_manager.PlayParticleSystem(Particle.Troll_SpawnLand, landPos.position + Vector3.left, Quaternion.Euler(-90, 0, 0));

            yield return new WaitForSeconds(0.4f);

            ac.Play("Idle");

            yield return new WaitForSeconds(0.5f);
        }
        else
        {
            SoundEffect intro = g.sound_manager.PlaySFX(SFX.TrollIntro, false, 0.5f, 1f);
            intro.audioSource.Pause();
            intro.audioSource.time = 22.5f;
            intro.audioSource.Play();

            ac.Play("Attack2");
            yield return new WaitForSeconds(0.3f);

            transform.DOMove(landPos.position + new Vector3(0, enemyHeight / 2f), 0.3f).SetEase(Ease.Linear);

            yield return new WaitForSeconds(0.3f);

            is_halfSecond.GenerateImpulseWithForce(1f);

            g.particle_manager.PlayParticleSystem(Particle.Troll_SpawnLand, landPos.position + Vector3.left, Quaternion.Euler(-90, 0, 0));

            yield return new WaitForSeconds(0.4f);

            ac.Play("Idle");

            yield return new WaitForSeconds(0.5f);

            g.sound_manager.musicTracks[(int)Music.BossMusic].Stop();
            g.sound_manager.musicTracks[(int)Music.BossMusic].volume = 1f;
            g.sound_manager.currentPlayingTrack = g.sound_manager.musicTracks[(int)Music.TestTrack1];
        }

        g.sound_manager.PlayMusic(Music.BossMusic, 0f, false);

        g.ui_manager.FadeInBossBar();

        //g.sound_manager.PlaySFX(SFX.TrollScream, false, 0.6f, 1f);

        yield return new WaitForSeconds(1f);

        StartCoroutine(LightsLoop());

        updateHealthbar = true;
        g.player_inputHandler.inputDisabled = false;

        g.hasSeenBossIntro = true;
    }

    private IEnumerator A_REPOSITION()
    {
        FoundPath path = g.path_finding.FindPathToPoint(g.player.transform.position, transform.position, false, 3f, 2, enemyHeight);

        if (path.pathNodes.Count < 2)
            yield break;

        ac.Play("Run");
        yield return WalkToGroundNode(path.pathNodes[1], WALK_SPEED);
        //ac.Play("Idle");
    }

    private IEnumerator A_GROUND_SLAM()
    {
        FacePlayer();

        ac.Play("Jump1");

        yield return new WaitForSeconds(0.333f);

        FacePlayer();

        ac.Play("Jump2");

        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;

        Vector3 jumpTargetPos = new Vector3(g.math.CapFloat(g.player.transform.position.x, LEFTMOST_X, RIGHTMOST_X), JUMP_Y);

        transform.DOJump(jumpTargetPos, 0f, 1, 0.5f).SetEase(Ease.Linear);

        yield return new WaitForSeconds(0.75f);

        ac.Play("Jump3");

        Vector3 slamTargetPos = new Vector3(jumpTargetPos.x, GROUND_Y);

        transform.DOMove(slamTargetPos, 0.2f).SetEase(Ease.Linear);

        rb.useGravity = true;

        g.hitbox_manager.SpawnBoxHitbox(HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(25, 0, true, new Vector2(faceDirection, 0)),
            footPosition.position,
            Quaternion.Euler(0, 0, 0),
            new Vector3(5f, 1f, 1f),
            0.2f,
            gameObject,
            false);

        yield return new WaitForSeconds(0.2f);

        g.particle_manager.PlayParticleSystem(Particle.Troll_SlamLand, footPosition.position, Quaternion.Euler(-90f, 0, 0));

        g.sound_manager.PlaySFX(SFX.TrollAttackStrong, false, 0.7f, 1f);

        BoxCollider leftShockwave = g.hitbox_manager.SpawnBoxHitbox(
            HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(8, 2f, true, Vector2.left),
            footPosition.position + new Vector3(0, 1f),
            Quaternion.Euler(0, 0, 0),
            new Vector3(1, 1, 1),
            3f,
            null);

        BoxCollider rightShockwave = g.hitbox_manager.SpawnBoxHitbox(
            HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(8, 2f, true, Vector2.right),
            footPosition.position + new Vector3(0, 1f),
            Quaternion.Euler(0, 0, 0),
            new Vector3(1, 1, 1),
            3f,
            null);

        GameObject trailLeft = Instantiate(EarthQuake);
        GameObject trailRight = Instantiate(EarthQuake);

        trailLeft.transform.position = leftShockwave.transform.position;
        trailRight.transform.position = rightShockwave.transform.position;

        trailLeft.transform.parent = leftShockwave.transform;
        trailRight.transform.parent = rightShockwave.transform;

        leftShockwave.transform.DOMoveX(transform.position.x - 50f, 3f).SetEase(Ease.Linear);
        rightShockwave.transform.DOMoveX(transform.position.x + 50f, 3f).SetEase(Ease.Linear);

        currentNode = g.path_finding.GroundNodeClosestToPoint(footPosition.position, 2f);

        yield return new WaitForSeconds(0.633f);

        ac.Play("Idle");

        groundSlamCooldown = 12f;
    }

    private IEnumerator A_RUSH()
    {
        bool rushLeft = transform.position.x > g.player.transform.position.x;
        PathNode node = g.path_finding.GroundNodeClosestToPoint(new Vector2(rushLeft ? LEFTMOST_X : RIGHTMOST_X, footPosition.position.y), 4f);

        FacePlayer();

        ac.Play("Roll1");

        g.sound_manager.PlaySFX(SFX.TrollScream, false, 0.45f, 0.9f);

        yield return new WaitForSeconds(2f);

        ac.Play("Run1");

        rushing = true;
        rushingSinCounterMovementTimer = 0;

        BoxCollider hitbox = g.hitbox_manager.SpawnBoxHitbox(HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(20, 0, false, new Vector2(faceDirection, 0)),
            transform.position + new Vector3(faceDirection * 4.5f, 0),
            Quaternion.Euler(0, 0, 0),
            new Vector3(1f, 6f, 1f),
            -1f,
            gameObject,
            false);

        yield return WalkToGroundNode(node, RUSH_SPEED);

        rushing = false;
        meshObject.transform.localRotation = Quaternion.Euler(0, meshObject.transform.localEulerAngles.y, 0);

        g.sound_manager.PlaySFX(SFX.TrollAttackStrong, false, 0.7f, 0.9f);

        //ac.Play("Roll3");
        ac.Play("Idle");

        Destroy(hitbox.gameObject);

        rb.linearVelocity = Vector3.zero;

        transform.DOJump(transform.position, 1f, 1, 0.3f);
        shieldVulnerable = true;

        //thingObject.transform.position = transform.position;
        foreach (ParticleSystem p in thingParticles)
            p.Play();

        currentNode = g.path_finding.GroundNodeClosestToPoint(footPosition.position, 2f);

        yield return new WaitForSeconds(0.5f);

        //ac.Play("Idle");

        yield return new WaitForSeconds(2.5f);

        shieldVulnerable = false;

        foreach (ParticleSystem p in thingParticles)
            p.Stop();

        rushCooldown = 12f;
    }

    private IEnumerator A_HEAVY_PUNCH()
    {
        FacePlayer();

        ac.Play("Attack2");

        Vector3 dir = faceDirection == 1 ? Vector3.right : Vector3.left;

        g.sound_manager.PlaySFX(SFX.TrollAttackLight, false, 0.6f, Random.Range(0.9f, 1.1f));

        yield return new WaitForSeconds(0.7f);

        BoxCollider hitbox = g.hitbox_manager.SpawnBoxHitbox(
            HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(20, 1f, true, dir),
            transform.position + new Vector3(dir.x * 3.5f, -2f),
            Quaternion.Euler(0, 0, 0),
            new Vector3(5f, 3.5f, 1),
            0.1f,
            gameObject,
            false);

        g.particle_manager.PlayParticleSystem(Particle.Troll_SlamAttack, footPosition.position + (dir * 2f), Quaternion.Euler(dir == Vector3.right ? -70f : -110f, 90f, 0));

        yield return new WaitForSeconds(0.3f);

        ac.Play("Idle");

        yield return new WaitForSeconds(1.2f);
    }

    private IEnumerator A_ATTACK_STRING()
    {
        FacePlayer();

        ac.Play("Attack1");

        Vector3 dir = faceDirection == 1 ? Vector3.right : Vector3.left;

        g.sound_manager.PlaySFX(SFX.TrollAttackLight, false, 0.5f, Random.Range(0.9f, 1.1f));

        yield return new WaitForSeconds(0.3f);

        BoxCollider hitbox1 = g.hitbox_manager.SpawnBoxHitbox(
            HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(10, 0, true, dir),
            transform.position + new Vector3(dir.x * 3.5f, -2f),
            Quaternion.Euler(0, 0, 0),
            new Vector3(5f, 3.5f, 1),
            0.2f,
            gameObject,
            false);

        g.particle_manager.PlayParticleSystem(Particle.Troll_SlamAttack, footPosition.position + (dir * 2f), Quaternion.Euler(dir == Vector3.right ? -70f : -110f, 90f, 0));

        yield return new WaitForSeconds(0.2f);

        PathNode node1 = g.path_finding.GroundNodeClosestToPoint(footPosition.position + (dir * 2f), 4f, edgeNodes);
        //node1 = null;

        if (node1 != null)
        {
            ac.Play("Run");
            yield return WalkToGroundNode(node1, ATTACK_MOVE_SPEED);
        }
        else
        {
            ac.Play("Idle");
            yield return new WaitForSeconds(0.35f);
        }

        FacePlayer();

        dir = faceDirection == 1 ? Vector3.right : Vector3.left;
        rb.linearVelocity = Vector3.zero;

        ac.Play("Attack1");

        dir = faceDirection == 1 ? Vector3.right : Vector3.left;
        rb.linearVelocity = Vector3.zero;

        yield return new WaitForSeconds(0.3f);

        BoxCollider hitbox3 = g.hitbox_manager.SpawnBoxHitbox(
            HitboxTarget.Player,
            g.hitbox_manager.HitboxAdditionalDataString(10, 0, true, dir),
            transform.position + new Vector3(dir.x * 3.5f, -2f),
            Quaternion.Euler(0, 0, 0),
            new Vector3(5f, 3.5f, 1),
            0.2f,
            gameObject,
            false);

        g.particle_manager.PlayParticleSystem(Particle.Troll_SlamAttack, footPosition.position + (dir * 2f), Quaternion.Euler(dir == Vector3.right ? -70f : -110f, 90f, 0));

        yield return new WaitForSeconds(0.2f);

        rb.linearVelocity = Vector3.zero;

        ac.Play("Idle");

        yield return new WaitForSeconds(1.5f);
    }

    private IEnumerator A_RETREAT()
    {
        FacePlayer();

        PathNode node = g.path_finding.GroundNodeClosestToPoint((Vector2)footPosition.position - new Vector2(faceDirection * 7f, 0), 3f);

        if (node == null)
            yield break;

        ac.Play("Back1");

        //g.sound_manager.PlaySFX(SFX.TrollRetreat, false, 0.7f, Random.Range(0.9f, 1.1f));

        transform.DOJump(node.position + new Vector2(0, enemyHeight / 2f), 1f, 1, 0.35f).SetEase(Ease.Linear);

        yield return new WaitForSeconds(0.125f);

        ac.Play("Back3");

        yield return new WaitForSeconds(0.225f);

        ac.Play("Idle");

        yield return new WaitForSeconds(0.4f);

        currentNode = node;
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

    public override void OnSpawn()
    {
        edgeNodes = new PathNode[edgeNodePositions.Length];
        for (int i = 0; i < edgeNodePositions.Length; i++)
        {
            edgeNodes[i] = g.path_finding.GroundNodeClosestToPoint(edgeNodePositions[i].position, 1f);
        }

        groundSlamCooldown = 0;
        rushCooldown = 0;

        Physics.IgnoreCollision(solidCollider, g.player_stateManager.solidCollider);

        //g.hitbox_manager.SpawnBoxHitbox(HitboxTarget.Player,
        //    g.hitbox_manager.HitboxAdditionalDataString(20, 1f, false, Vector2.up),
        //    transform.position + new Vector3(0, 2.5f),
        //    Quaternion.Euler(0, 0, 0),
        //    new Vector3(3f, 1f, 1f),
        //    -1f,
        //    gameObject,
        //    true);
    }

    public override void OnUpdate()
    {
        if (state == E3_State.Dead)
            return;

        if (groundSlamCooldown > 0)
            groundSlamCooldown -= Time.deltaTime;

        if (rushCooldown > 0)
            rushCooldown -= Time.deltaTime;

        if (HasFlippedX())
            faceDirection = 1;
        else
            faceDirection = -1;

        if (rushing)
        {
            rushingSinCounterMovementTimer += Time.deltaTime;

            //meshObject.transform.localRotation = Quaternion.Euler(0, meshObject.transform.localEulerAngles.y, rushingSinCounterMovementTimer * 720f);
        }
    }

    private void ScreamStart()
    {
        StartAction(a_scream);
    }

    private void ScreamUpdate()
    {
        if (!performingAction)
        {
            ChangeState(E3_State.Reposition);
        }
    }

    private void RepositionStart()
    {
        doneHeavy = Random.Range(0, 2) == 0;
    }

    private void RepositionUpdate()
    {
        float playerXDistance = Mathf.Abs(transform.position.x - g.player.transform.position.x);

        if (playerXDistance < ATTACK_SPOT_RANGE)
        {
            QueueEventAfterAction(() => { ChangeState(E3_State.Attack); });

            return;
        }
        
        if (!performingAction)
        {
            if (groundSlamCooldown <= 0 && Random.Range(0, 4) == 0)
            {
                StartAction(a_groundSlam);
            }
            else if (rushCooldown <= 0 && Random.Range(0, 4) == 0 && shielded)
            {
                StartAction(a_rush);
            }
            else
            {
                StartAction(a_reposition);
            }
        }
    }

    private void AttackStart()
    {

    }

    private void AttackUpdate()
    {
        float playerXDistance = Mathf.Abs(transform.position.x - g.player.transform.position.x);

        if (playerXDistance > ATTACK_STAY_RANGE)
        {
            QueueEventAfterAction(() => { ChangeState(E3_State.Reposition); });

            return;
        }

        if (!performingAction)
        {
            int random = Random.Range(0, 100);

            if (random > 66 ||
                (edgeNodes.Contains(currentNode) && Mathf.Abs(transform.position.x) < Mathf.Abs(g.player.transform.position.x)))
            {
                StartAction(a_retreat);
            }
            else if (doneHeavy)
            {
                StartAction(a_attackString);
                doneHeavy = false;
            }
            else
            {
                StartAction(a_heavyPunch);
                doneHeavy = true;
            }
        }
    }

    private void DeadStart()
    {

    }

    private void DeadUpdate()
    {

    }

    public override void OnFixedUpdate()
    {

    }

    public override void OnHurt(int damage)
    {
        if (hp < (maxHp / 4) * shields)
        {
            hp = (maxHp / 4) * shields;

            if (!shielded && !shieldVulnerable)
            {
                g.ui_manager.redBossBarFill.DOFade(0, 0.5f);
                g.ui_manager.redBossBarBG.DOFade(0, 0.5f);

                g.ui_manager.blueBossBarFill.DOFade(1, 0.5f);
                g.ui_manager.blueBossBarBG.DOFade(1, 0.5f);

                shielded = true;
            }
        }
        else if (!updateHealthbar)
        {
            hp = g.math.CapInteger(hp + damage, 0, 1000);
        }

        if (shieldVulnerable && shields > 0)
        {
            shields--;
            shieldVulnerable = false;

            foreach (ParticleSystem p in thingParticles)
                p.Stop();

            g.ui_manager.blueBossBarFill.DOFade(0, 0.5f);
            g.ui_manager.blueBossBarBG.DOFade(0, 0.5f);

            g.ui_manager.redBossBarFill.DOFade(1, 0.5f);
            g.ui_manager.redBossBarBG.DOFade(1, 0.5f);

            for (int i = 0; i < 20; i++)
                g.player_stateManager.SpawnHealthPickup(transform.position, g.math.RandomDir().normalized);
            g.sound_manager.PlaySFX(SFX.HealthPickup, false, 1f, 1f);
            shielded = false;
        }

        if (updateHealthbar)
        {
            g.ui_manager.redBossBar.value = (float)hp / maxHp;
            g.ui_manager.blueBossBar.value = (float)hp / maxHp;
        }

        g.player_stateManager.hitStun += 0.05f;

        iFrames = 0.25f;
    }

    public override IEnumerator OnDeath()
    {
        g.ui_manager.redBossBar.value = 0f;
        g.ui_manager.blueBossBar.value = 0f;

        g.ui_manager.FadeOutBossBar();

        g.sound_manager.PlaySFX(SFX.TrollScream, false, 1f, 0.6f);

        g.player_stateManager.hitStun += 0.2f;

        for (int i = 0; i < 50; i++)
        {
            g.player_stateManager.SpawnHealthPickup(transform.position, g.math.RandomDir());
        }
        g.sound_manager.PlaySFX(SFX.HealthPickup, false, 1f, 1f);
        g.sound_manager.StopMusic(0f);

        meshObject.gameObject.SetActive(false);
        ChangeState(E3_State.Dead);

        updateHealthbar = false;
        hp = 1000;

        yield return new WaitForSeconds(2f);

        g.player_stateManager.FreezePlayer();
        g.sound_manager.StopAllSFXs();

        g.ui_manager.blackFadeImage.DOFade(1f, 5f);

        yield return new WaitForSeconds(7f);

        g.ui_manager.outroLogo.DOFade(1f, 5f).SetEase(Ease.Linear);

        yield return new WaitForSeconds(5f);

        g.ui_manager.outroBG.DOFade(1f, 5f).SetEase(Ease.Linear);

        yield return new WaitForSeconds(3f);

        g.sound_manager.PlayMusic(Music.OutroMusic, 0f, false, 0.5f, 1f, 0, false);

        g.ui_manager.outroTransform.rectTransform.DOLocalMoveY(12000f, 100f).SetEase(Ease.Linear);
        g.ui_manager.outroBG.rectTransform.DOLocalMoveY(1080f, 100f).SetEase(Ease.Linear);

        yield return new WaitForSeconds(100f);

        g.ui_manager.blackFadeImage.color = new Color(0, 0, 0, 0);

        SceneManager.LoadScene("MainMenu");
    }
}
