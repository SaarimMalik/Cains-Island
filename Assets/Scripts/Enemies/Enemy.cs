using UnityEngine;

public enum EnemyType
{

}

public abstract class Enemy : MonoBehaviour
{
    Global g;

    EnemyType enemyType;

    int hp;

    float sightRange;
    float attackRange;

    float attackCooldown;

    void Awake()
    {
        g = Global.Instance;
    }

    private void Start()
    {
        OnSpawn();
    }

    void Update()
    {
        float distanceToPlayer = Vector2.Distance(g.player.transform.position, transform.position);

        if (distanceToPlayer <= attackRange && attackCooldown <= 0)
        {
            Attack();
        }
        else if (distanceToPlayer <= sightRange)
        {
            ApproachPlayer();
        }
        else
        {
            RoamingRoutine();
        }
    }

    public abstract void ApproachPlayer();

    public abstract void Attack();

    public abstract void RoamingRoutine();

    public abstract void Hurt();

    public abstract void Death();

    public abstract void OnSpawn();
}
