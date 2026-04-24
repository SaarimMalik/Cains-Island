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

    private void Start()
    {
        g = Global.Instance;
        col = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>();

        StartCoroutine(BulletLife());
    }

    private void Update()
    {
        
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = bulletDirection.normalized * speed * Time.deltaTime;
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
                Destroy(this.gameObject);

            }
        }
    }

}
