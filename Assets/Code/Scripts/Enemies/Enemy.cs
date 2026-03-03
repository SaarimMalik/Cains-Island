using UnityEngine;

public enum EnemyType
{
    GroundEnemy1
}

public enum EnemyState
{
    Roaming,
    Approaching,
    Attacking
}

public abstract class Enemy : MonoBehaviour
{
    [HideInInspector] public Global g;

    [HideInInspector] public Rigidbody rb;
    [HideInInspector] public Collider solidCollider;
    [HideInInspector] public Collider triggerCollider;

    public EnemyType enemyType;

    public int hp;

    public float sightRange;
    public float attackRange;

    [HideInInspector] public float attackCooldown;
    [HideInInspector] public float iFrames;

    [HideInInspector] public bool startedRoaming = false;
    [HideInInspector] public bool startedApproaching = false;
    [HideInInspector] public bool startedAttacking = false;
    [HideInInspector] public EnemyState enemyState = EnemyState.Roaming;
    private EnemyState _enemyState = EnemyState.Approaching;

    void Awake()
    {
        g = Global.Instance;

        rb = GetComponent<Rigidbody>();
        solidCollider = transform.GetChild(0).GetComponent<Collider>();
        triggerCollider = GetComponent<Collider>();

        Physics.IgnoreCollision(solidCollider, g.player_movement.solidCollider);
    }

    private void Start()
    {
        OnSpawn();
    }

    void Update()
    {
        float distanceToPlayer = Vector2.Distance(g.player.transform.position, transform.position);

        if (attackCooldown > 0)
            attackCooldown -= Time.deltaTime;

        if (iFrames > 0)
            iFrames -= Time.deltaTime;

        if (distanceToPlayer <= attackRange && attackCooldown <= 0)
        {
            enemyState = EnemyState.Attacking;

            if (enemyState != _enemyState)
                startedAttacking = true;

            Attack();

            startedAttacking = false;
        }
        else if (distanceToPlayer <= sightRange)
        {
            enemyState = EnemyState.Approaching;

            if (enemyState != _enemyState)
                startedApproaching = true;

            ApproachPlayer();

            startedApproaching = false;
        }
        else
        {
            enemyState = EnemyState.Roaming;

            if (enemyState != _enemyState)
                startedRoaming = true;

            RoamingRoutine();

            startedRoaming = false;
        }

        _enemyState = enemyState;
    }

    public abstract void ApproachPlayer();

    public abstract void Attack();

    public abstract void RoamingRoutine();

    public abstract void Hurt(int damage);

    public abstract void Death();

    public abstract void OnTouchPlayer();

    public abstract void OnSpawn();
}
