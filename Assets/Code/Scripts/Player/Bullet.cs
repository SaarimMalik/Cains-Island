using UnityEngine;

public class Bullet : MonoBehaviour
{
    private CircleCollider2D _collider;
    
    [SerializeField] private float _bulletSpeed;
    [SerializeField] LayerMask whatIsGrapplable;
    [HideInInspector] public Vector3 bulletDirection;
    private bool _hitValid = false;
    private Vector2 _grapplePoint;
    private Transform _hitTransform;


    void Start()
    {
        _collider = GetComponent<CircleCollider2D>();
    }

    private void FixedUpdate()
    {
        if (!_hitValid)
        {
            transform.position += bulletDirection * _bulletSpeed * Time.deltaTime;
        }
        if(_hitValid)
        {
            _grapplePoint = transform.position;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & whatIsGrapplable) != 0)
        {
            _hitValid = true;
            this.transform.parent = other.transform; //become child of what we hit so we move with it
            _hitTransform = other.transform;
        }
        else
        {
            _hitValid = false;
        }
    }

    public void Explode(float explosionPower, float explosionRadius)
    {
        Vector3 explosionPos = transform.position;
        Collider[] affectedColliders = Physics.OverlapSphere(explosionPos, explosionRadius);
        foreach(Collider collider in affectedColliders)
        {
            Rigidbody rb = collider.GetComponent<Rigidbody>();
            if(rb != null && collider.CompareTag("Player"))
            {
                rb.AddExplosionForce(explosionPower, explosionPos, explosionRadius);
            }
        }
    }

    public Transform GetHitTransform()
    {
        return _hitTransform;
    }

    public bool HitValidTarget()
    {
        return _hitValid;
    }

    public Vector2 GetGrapplePoint()
    {
        return _grapplePoint;
    }
}
