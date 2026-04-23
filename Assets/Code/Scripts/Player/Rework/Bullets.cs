using UnityEngine;
using System.Collections;

public class Bullets : MonoBehaviour
{
    Collider col;
    Rigidbody rb;
    

    [SerializeField] private float speed;
    public Vector3 bulletDirection;
    public bool isGrapple = false;

    private void Start()
    {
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

}
