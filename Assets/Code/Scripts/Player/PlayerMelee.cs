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
            if(Input.GetKeyDown(KeyCode.F))
            {
                playerAnim.Play("PlayerMelee");
                //Debug.Log("Tried Melee");
                Collider[] enemiesToDamage = Physics.OverlapSphere(AttackPos.position, AttackRange, enemyLayer);
                for(int i = 0; i< enemiesToDamage.Length; i++)
                {
                    enemiesToDamage[i].GetComponent<GroundEnemy1>().Hurt(damage);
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
