using UnityEngine;

public class Bullet : MonoBehaviour
{
    private CircleCollider2D _collider;
    private Rigidbody2D _rb;
    [SerializeField] private float _bulletSpeed;
    [HideInInspector] public Vector3 bulletDirection;

    void Start()
    {
        _collider = GetComponent<CircleCollider2D>();
        _rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += bulletDirection * _bulletSpeed * Time.deltaTime;
    }
}
