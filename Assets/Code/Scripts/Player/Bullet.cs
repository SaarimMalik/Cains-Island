using UnityEngine;

public class Bullet : MonoBehaviour
{
    private CircleCollider2D _collider;
    
    [SerializeField] private float _bulletSpeed;
    [SerializeField] LayerMask whatIsGrapplable;
    [HideInInspector] public Vector3 bulletDirection;
    [SerializeField] private bool _hitValid = false;
    private Vector2 _grapplePoint;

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
    }

    private void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & whatIsGrapplable) != 0)
        {
            _hitValid = true;
            _grapplePoint = transform.position;
        }
        else
        {
            _hitValid = false;
        }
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
