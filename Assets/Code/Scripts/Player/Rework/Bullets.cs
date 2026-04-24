using UnityEngine;
using System.Collections;

public class Bullets : MonoBehaviour
{

    Global g;

    Collider col;
    Rigidbody rb;
    

    [SerializeField] private float speed;
    public Vector3 bulletDirection;
    public bool isGrapple = false;
    private int damage = 50;

    private Enemy enemyScript = null;

    [HideInInspector] public Vector3 hitPosition;
    
    private bool hitValid = false;
    private Transform hitTransform;

    private void Start()
    {
        g = Global.Instance;
        col = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>();

        StartCoroutine(BulletLife());
    }

    private void Update()
    {
        if(hitValid)
        {
            rb.isKinematic = true;
        }
    }

    private void FixedUpdate()
    {
        if(!hitValid)
        {
            rb.linearVelocity = bulletDirection.normalized * speed * Time.deltaTime;
        }
        
    }

    private IEnumerator BulletLife()
    {
        yield return new WaitForSeconds(5f);
        Destroy(this.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(!isGrapple)  //for hurtBullet
        {
            if (collision.transform.CompareTag("Enemy"))
            {
                enemyScript = collision.gameObject.GetComponent<Enemy>();
                enemyScript.Hurt(damage);
            }
            Destroy(this.gameObject);
        }
        else
        {
            if (((1 << collision.gameObject.layer) & g.player_stateManager.grappleLayer) != 0)
            {
                hitValid = true;
                this.transform.parent = collision.transform;
                hitTransform = collision.transform;
            }
            else
            {
                Destroy(this.gameObject);
            }
        }
    }

    public Transform GetHitTransform()
    {
        return hitTransform;
    }

    public bool HitValidTarget()
    {
        return hitValid;
    }

}
