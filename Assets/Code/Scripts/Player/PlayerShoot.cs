using UnityEngine;
using System.Collections;

public class PlayerShoot : MonoBehaviour
{
    Global g;
    private Rigidbody _rb;
    private bool freeze = false;

    [Header("Shoot Point")]
    [SerializeField] private Transform _shootPoint;
    private float _shootAngle;

    public SoundEffect magnetLoop;

    [Header("Bullet Variables")]
    [SerializeField] private GameObject _bullet;
    [SerializeField] private float _bulletLifeTime;
    private GameObject _bulletCopy = null;
    private Bullet _bulletScript;
    private bool canShoot = true;
    [SerializeField] private float _shootCooldown;

    [Header("Grappling Variables")]
    [SerializeField] private float _grappleSpeed;
    private bool canGrapple = false;
    private Vector3 _grapplePoint;
    private bool grapplingToEnemy = false;
    public Transform _grappleTargetTransform { get; private set; }
    public bool _isGrappling { get; private set; }

    [Header("Pushing Variables")]
    [SerializeField] private float _pushPower;
    [SerializeField] private float _pushRadius;

    private void Start()
    {
        g = Global.Instance;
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

    public void Freeze(bool frozen)
    {
        freeze = frozen;
    }

    private void Update()
    {
        if (freeze) return; //in main menu

        PointToCursor();

        if(_bulletCopy !=null)
        {
            if(_bulletScript.HitValidTarget())
            {
                _grapplePoint = _bulletScript.GetGrapplePoint();
                _grappleTargetTransform = _bulletScript.GetHitTransform();
                canGrapple = true;

                if (_grappleTargetTransform.GetComponent<Enemy>() != null)
                    grapplingToEnemy = true;
                else
                    grapplingToEnemy = false;
            }
        }

        //input 
        if (Input.GetButtonDown("Fire1") && canShoot)
        {
            StartCoroutine(Shoot());
        }
        if (Input.GetButtonDown("Fire2") && canGrapple && _bulletCopy != null)
        {
            StartGrapple();
        }
        if(Input.GetKeyDown(KeyCode.Q) && _isGrappling)
        {
            //EndGrapple();
        }
        if(Input.GetKeyDown(KeyCode.E) && !_isGrappling)
        {
            Push();
        }

        
    }

    private void FixedUpdate()
    {
        if (_isGrappling)
        {
            //g.player_movement.canMove = false;
            Vector3 direction = (_grapplePoint - transform.position).normalized;
            _rb.linearVelocity = direction * _grappleSpeed;

            if ((!grapplingToEnemy && Vector3.Distance(transform.position, _grapplePoint) < 1.2f && _grappleTargetTransform.GetComponent<Enemy>() == null)
                || (grapplingToEnemy && _grappleTargetTransform.GetComponent<Enemy>() == null))
            {
                //EndGrapple();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!_isGrappling) return;

        if (_grappleTargetTransform.GetComponent<Enemy>() != null) return;

        Vector3 direction = (_grapplePoint - transform.position).normalized;

        foreach (ContactPoint contact in collision.contacts)    //check the surface normal of what we collided with & compare it's angle to our traveling direction
        {
            float dotProd = Vector3.Dot(direction, contact.normal); // Dot product = -1 means it's completely opposite us and 0 means it perpendicular, 1 means same direction

            if(dotProd < -0.7f)
            {
                //EndGrapple();
                return;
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
        StartCoroutine(ShootCD());
        canGrapple = false;
        if(_bulletCopy != null) //destroy existing bullet
        {
            Destroy(_bulletCopy);
            _bulletCopy = null;
        }
        _bulletCopy = Instantiate(_bullet, _shootPoint.position, Quaternion.identity); //make bullet
        _bulletScript = _bulletCopy.GetComponent<Bullet>();
        _bulletScript.bulletDirection = _shootPoint.right;
        g.sound_manager.PlaySFX(SFX.GunShoot, false, 1f, 1f);
        yield return new WaitForSeconds(_bulletLifeTime);
        if( !_bulletScript.HitValidTarget()) //only destroy if it didn't hit something
        {
            Destroy(_bulletCopy);
            _bulletCopy = null;
        }
    }

    IEnumerator ShootCD()
    {
        canShoot = false;
        yield return new WaitForSeconds(_shootCooldown);
        canShoot = true;
    }

    private void StartGrapple()
    {
        _isGrappling = true;
        canGrapple = false;
        canShoot = false;
        //_rb.isKinematic = true;
        _rb.useGravity = false;
        //g.sound_manager.PlaySFX(SFX.MagnetPull, false, 1f, 1f);
        //magnetLoop = g.sound_manager.PlaySFX(SFX.MagnetLoop, true, 1f, 1f);
    }

    //public void EndGrapple()
    //{
    //    _isGrappling = false;
    //    if(magnetLoop != null)
    //        magnetLoop.audioSource.Stop();
    //    g.sound_manager.PlaySFX(SFX.ImpactDirt, false, 1f, 1f);
    //    if (_bulletCopy != null)
    //    {
    //        Destroy(_bulletCopy);
    //        _bulletCopy = null;
    //        canShoot = true;
    //    }
    //    canGrapple = false;
    //    //_rb.isKinematic = false;
    //    _rb.useGravity = true;
    //    g.player_movement.SetJustGrappled(true);
    //    g.player_movement.canMove = true;

    //    g.player_stats.iFrames = 0.25f;

    //    grapplingToEnemy = false;
    //}

    private void Push()
    {
        if(_bulletCopy!= null)
        {
            if(!g.player_stateManager.GroundCheck())
            {
                _bulletScript.Explode(_pushPower * 2, _pushRadius);
            }
            else
            {
                _bulletScript.Explode(_pushPower, _pushRadius);
            }
            Destroy(_bulletCopy);
            _bulletCopy = null;
        }
    }
}
