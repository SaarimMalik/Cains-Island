using UnityEngine;

public class PlayerMelee : MonoBehaviour
{
    Global g;

    private bool freeze = false;

    public float timeBtwAttack = 0f;
    public float StartTimeBtwAttack;

    public Transform AttackPos;
    public float AttackRange;
    public LayerMask enemyLayer;
    public int damage;
    public Animator playerAnim;

    private void Start()
    {
        g = Global.Instance;
    }

    public void Freeze(bool frozen)
    {
        freeze = frozen;
    }

    private void Update()
    {
        if (freeze) return; //in main menu

        if(timeBtwAttack <= 0)
        {
            if(Input.GetMouseButtonDown(1))
            {
                playerAnim.Play("PlayerMelee");

                g.hitbox_manager.SpawnBoxHitbox(HitboxTarget.Enemy,
                    g.hitbox_manager.HitboxAdditionalDataString(50, 1f, true, Vector2.right /** g.player_movement._direction*/),
                    AttackPos.position,
                    Quaternion.identity,
                    new Vector3(3.5f, 2.5f, 1f),
                    0.3f,
                    gameObject);

                Collider[] enemiesToDamage = Physics.OverlapSphere(AttackPos.position, AttackRange, enemyLayer);
                for(int i = 0; i< enemiesToDamage.Length; i++)
                {
                    //enemiesToDamage[i].GetComponent<Enemy>().Hurt(damage);
                    Debug.Log("Dealt Damage ");
                }
                timeBtwAttack = StartTimeBtwAttack;
            }   
        }
        else
        {
            timeBtwAttack -= Time.deltaTime;
        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(AttackPos.position, AttackRange);
    }
}
