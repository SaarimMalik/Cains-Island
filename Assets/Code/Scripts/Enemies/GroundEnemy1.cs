using DG.Tweening;
using UnityEngine;

enum ApproachState
{
    NotStarted,
    DiggingDown,
    Digging
}

enum AttackState
{
    NotStarted,
    CooldownBeforeAttack,
    Jump,
    CooldownAfterAttack
}

public class GroundEnemy1 : Enemy
{
    SpriteRenderer sr;

    private ApproachState approachState = ApproachState.NotStarted;
    private Tween approachDigTween;
    private float digSpeed = 6f;

    private AttackState attackState = AttackState.NotStarted;
    private Tween attackTween;
    private float cooldownBeforeAttack = 0.5f;
    private float cooldownAfterAttack = 1.5f;
    private float cooldownAfterAttackTimer;

    [SerializeField] private GameObject groundObject;
    private float minX;
    private float maxX;

    private bool takeDamageKnockback = true;

    private Vector3 startPos;
    private float initialSightRange;

    private ParticleSystem digParticles;

    public override void OnSpawn()
    {
        sr = GetComponent<SpriteRenderer>();

        Collider groundCollider = groundObject.GetComponent<Collider>();

        minX = groundCollider.bounds.min.x + 0.75f;
        maxX = groundCollider.bounds.max.x - 0.75f;

        startPos = transform.position;
        initialSightRange = sightRange;

        digParticles = transform.GetChild(1).GetComponent<ParticleSystem>();
    }

    public override void RoamingRoutine()
    {
        if (startedRoaming)
        {
            if (approachState != ApproachState.NotStarted)
            {
                sightRange = 0f;

                approachDigTween.Kill();
                triggerCollider.enabled = true;

                digParticles.Stop();

                transform.DOMoveY(startPos.y, 0.5f).OnComplete(() =>
                {
                    takeDamageKnockback = true;
                    rb.useGravity = true;
                    solidCollider.enabled = true;

                    sightRange = initialSightRange;
                });
            }
        }
    }

    public override void ApproachPlayer()
    {
        if (startedApproaching)
        {
            approachState = ApproachState.NotStarted;
        }

        switch (approachState)
        {
            case ApproachState.NotStarted:
                {
                    takeDamageKnockback = false;
                    rb.useGravity = false;
                    solidCollider.enabled = false;
                    rb.linearVelocity = Vector3.zero;

                    approachState = ApproachState.DiggingDown;
                    approachDigTween = transform.DOMoveY(startPos.y - 1.5f, 0.5f).SetEase(Ease.OutBounce).OnComplete(() =>
                    {
                        approachState = ApproachState.Digging;
                        triggerCollider.enabled = false;

                        digParticles.Play();
                    });

                    break;
                }
            case ApproachState.DiggingDown:
                {
                    break;
                }
            case ApproachState.Digging:
                {
                    float distanceToPlayerX = g.player.transform.position.x - transform.position.x;

                    transform.position += new Vector3(
                        (distanceToPlayerX / Mathf.Abs(distanceToPlayerX))
                        * digSpeed * Time.deltaTime, 0, 0);

                    if (transform.position.x > maxX)
                        transform.position = new Vector3(maxX, transform.position.y, transform.position.z);
                    else if (transform.position.x < minX)
                        transform.position = new Vector3(minX, transform.position.y, transform.position.z);

                    if (Mathf.Abs(distanceToPlayerX) < 0.5f)
                    {
                        attackRange = 1000f;
                        approachState = ApproachState.NotStarted;
                    }

                    break;
                }
        }
    }

    public override void Attack()
    {
        if (startedAttacking)
        {
            attackState = AttackState.NotStarted;
        }

        switch (attackState)
        {
            case AttackState.NotStarted:
                {
                    attackState = AttackState.CooldownBeforeAttack;

                    attackTween = transform.DOMoveY(startPos.y + 3f, 0.5f).SetDelay(cooldownBeforeAttack).SetEase(Ease.OutCubic)
                        .OnStart(() =>
                        {
                            attackState = AttackState.Jump;
                            triggerCollider.enabled = true;

                            digParticles.Stop();
                        })
                        .OnComplete(() =>
                        {
                            rb.useGravity = true;
                            solidCollider.enabled = true;
                            takeDamageKnockback = true;

                            cooldownAfterAttackTimer = cooldownAfterAttack;
                            attackState = AttackState.CooldownAfterAttack;
                        });

                    break;
                }
            case AttackState.CooldownBeforeAttack:
                {
                    break;
                }
            case AttackState.Jump:
                {
                    break;
                }
            case AttackState.CooldownAfterAttack:
                {
                    if (cooldownAfterAttackTimer > 0)
                    {
                        cooldownAfterAttackTimer -= Time.deltaTime;
                    }
                    else
                    {
                        attackRange = 0f;
                    }

                    break;
                }
        }
    }

    public override void Hurt(int damage)
    {
        if (hp - damage <= 0)
        {
            Death();
            return;
        }

        g.game_manager.hitStun += 0.05f;

        sr.color = Color.red;
        sr.DOColor(Color.white, 0.5f);

        hp -= damage;

        if (takeDamageKnockback)
            rb.AddForce(Vector3.up * 1000f);
    }

    public override void Death()
    {
        Destroy(gameObject);
    }

    public override void OnTouchPlayer()
    {
        g.player_stats.DamagePlayer(20);
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Bullet") && iFrames <= 0)
        {
            Debug.Log(hp);

            Hurt(50);

            //Destroy(collision.gameObject);
            iFrames = 0.1f;
        }

        if (collision.CompareTag("Player"))
        {
            OnTouchPlayer();
        }
    }
}
