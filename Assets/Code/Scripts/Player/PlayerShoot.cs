using UnityEngine;
using System.Collections;

public class PlayerShoot : MonoBehaviour
{
    private Rigidbody _rb;

    [Header("Shoot Point")]
    [SerializeField] private Transform _shootPoint;
    private float _shootAngle;

    [Header("Bullet Variables")]
    [SerializeField] private GameObject _bullet;
    [SerializeField] private float _bulletLifeTime;
    private GameObject _bulletCopy = null;
    private Bullet _bulletScript;
    private bool canShoot = true;

    [Header("Grappling Variables")]
    [SerializeField] private float _grappleSpeed;
    private bool canGrapple = false;
    private Vector3 _grapplePoint;
    private bool _isGrappling = false;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    public void ResetAll()
    {
        canShoot = true;
        canGrapple = false;
        _isGrappling = false;
        if(_bulletCopy != null)
        {
            Destroy(_bulletCopy);
            _bulletCopy = null;
        }
        _rb.isKinematic = false;
    }

    private void Update()
    {
        PointToCursor();

        if(_bulletCopy !=null)
        {
            if(_bulletScript.HitValidTarget())
            {
                _grapplePoint = _bulletScript.GetGrapplePoint();
                canGrapple = true;
                Destroy(_bulletCopy);
                _bulletCopy = null;
                canShoot = true;
            }
        }

        //input 
        if (Input.GetButtonDown("Fire1") && canShoot)
        {
            StartCoroutine(Shoot());
        }
        if (Input.GetButtonDown("Fire2") && canGrapple)
        {
            StartGrapple();
        }
    }

    private void FixedUpdate()
    {
        if (_isGrappling)
        {
            Vector3 currentPos = _rb.position;
            Vector3 newPos = Vector3.MoveTowards(currentPos, _grapplePoint, _grappleSpeed * Time.deltaTime);
            _rb.MovePosition(newPos);

            if (Vector3.Distance(newPos, _grapplePoint) < 0.2f)
            {
                EndGrapple();
                
            }
        }
    }

    private void PointToCursor()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -10; //distance between camera and objects on scene
        Vector3 objectPos = Camera.main.WorldToScreenPoint(_shootPoint.position);
        mousePos.x = mousePos.x - objectPos.x;
        mousePos.y = mousePos.y - objectPos.y;
        _shootAngle = Mathf.Atan2(mousePos.y, mousePos.x) * Mathf.Rad2Deg;
        _shootPoint.rotation = Quaternion.Euler(new Vector3(0, 0, _shootAngle));
    }

    IEnumerator Shoot()
    {
        canShoot = false;
        canGrapple = false;
        _bulletCopy = Instantiate(_bullet, _shootPoint.position, Quaternion.identity); //make bullet
        _bulletScript = _bulletCopy.GetComponent<Bullet>();
        _bulletScript.bulletDirection = _shootPoint.right;
        yield return new WaitForSeconds(_bulletLifeTime);
        Destroy(_bulletCopy);
        _bulletCopy = null;
        canShoot = true;

    }

    private void StartGrapple()
    {
        _isGrappling = true;
        canGrapple = false;
        canShoot = false;
        _rb.isKinematic = true;
    }

    private void EndGrapple()
    {
        _isGrappling = false;
        canShoot = true;
        canGrapple = false;
        _rb.isKinematic = false;
    }
}
