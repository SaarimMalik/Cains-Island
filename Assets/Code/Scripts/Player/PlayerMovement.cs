using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem.LowLevel;
using Unity.Cinemachine;
using Unity.VisualScripting;

public class PlayerMovement : MonoBehaviour
{
    Global g;
    private bool freeze = false; 

    [Header("Components")]
    public SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject _thingsToFlip;
    public Rigidbody rb3D;
    public Collider solidCollider;
    private BoxCollider _ownCollider;
    [SerializeField] private BoxCollider _triggerCollider;
    //[SerializeField] private BoxCollider _ledgeCollider;
    public Animator playerAnim;

    [Header("Input")]


    [Header("Movement")]
    [SerializeField] private float speed = 8f;
    private bool _isFacingRight = true;
    [HideInInspector] public int _direction = 1;
    private float _horizontal;
    private Vector3 _startPosition;
    [HideInInspector] public bool canMove = true;
    public bool ledgeDetected = false;
    private GameObject _ledgeCheck;

    private CinemachinePositionComposer camFollow;
    public bool inCombat = false;


    [Header("Jumping")]
    [SerializeField] private float _groundCheckRadius;
    [SerializeField] private float _fallGravity = 20f;
    [SerializeField] private float jumpPower = 20f;
    [SerializeField] private int _jumpBufferFrames;
    [SerializeField] private int _maxAirJumps;
    [SerializeField] private float _coyoteTime;
    private int _jumpBufferCounter = 0;
    [SerializeField] private int _airJumpCounter = 0;
    private float _coyoteTimeCounter = 0f;
    private bool _justGrappled = false;

    [Header("GroundCheck")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [Header("Dashing")]
    [SerializeField] private float _dashSpeed;
    [SerializeField] private float _dashTime;
    [SerializeField] private float _dashCD;
    private int _dashBufferCounter = 0;
    private int _dashBufferFrames;
    [SerializeField] private bool _canDash = true;
    [SerializeField] private bool _dashing = false;
    [SerializeField] private bool _dashed = false;

    [Header("Ledging Info")]
    [SerializeField] private Vector2 offset1;
    [SerializeField] private Vector2 offset2;
    private Vector3 _climbStartPosition;
    private Vector3 _climbEndPosition;

    private bool _canGrabLedge = true;
    private bool _canClimb;

    private bool cameraZoomed = false;

    void Awake()
    {
        g = Global.Instance;

        rb3D = GetComponent<Rigidbody>();
    }

    void Start()
    {
        _startPosition = transform.position;
        _dashBufferFrames = _jumpBufferFrames;
        _ownCollider = GetComponent<BoxCollider>();
        _ledgeCheck = GetComponentInChildren<LedgeDetection>().gameObject;

        camFollow = g.followCam.GetComponent<CinemachinePositionComposer>();
    }

    public void Freeze(bool frozen)
    {
        freeze = frozen;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("CameraZoom"))
        {
            camFollow.TargetOffset.z = Mathf.Lerp(camFollow.TargetOffset.z, 7f, Time.deltaTime * 5f);
            cameraZoomed = false;
        }
    }

    void Update()
    {
        if(freeze)
        {
            rb3D.useGravity = false;
        }
        if (freeze) return; //in main menu

        playerAnim.SetBool("canClimb", _canClimb);
        //Debug.Log(ledgeDetected);

        //read input

        if (g.player_stats.stunTimer <= 0f) //hitstun
        {
            _horizontal = Input.GetAxisRaw("Horizontal");
            
            if(inCombat && !cameraZoomed)
            {
                camFollow.TargetOffset.z = Mathf.Lerp(camFollow.TargetOffset.z, 0f, Time.deltaTime * 5f);
                
            }
            else if(!inCombat && !cameraZoomed)
            {
                camFollow.TargetOffset.z = Mathf.Lerp(camFollow.TargetOffset.z, 7f, Time.deltaTime * 5f);
               
            }

                UpdateJumpVariables();
            DashInput();

            if (_dashing) return;
            Flip();

            Jump();

            Dash();

            //CheckForLedge();
        }
    }

    private void FixedUpdate()
    {
        if (_dashing || freeze || g.player_stats.stunTimer >0) return;
        Move();
    }

    private void CheckForLedge()
    {
        if(ledgeDetected && _canGrabLedge)
        {
            _canGrabLedge = false;

            Vector3 ledgePosition = GetComponentInChildren<LedgeDetection>().transform.position;

            
            if(!_isFacingRight)
            {
                _climbStartPosition = ledgePosition + new Vector3(-offset1.x, offset1.y, 0f);
                _climbEndPosition = ledgePosition + new Vector3(-offset2.x, offset2.y, 0f);
            }
            else
            {
                _climbStartPosition = ledgePosition + new Vector3 (offset1.x, offset1.y, 0f);
                _climbEndPosition = ledgePosition + new Vector3(offset2.x, offset2.y, 0f);
            }
            

            _canClimb = true;
            canMove = false;
            rb3D.useGravity = false;
            rb3D.linearVelocity = Vector3.zero;
            transform.position = _climbStartPosition;
        }
    }

    public void LedgeClimbOver()    //this is called from animation event
    {
        _canClimb = false;
        canMove = true;
        rb3D.useGravity = true;
        transform.position = _climbEndPosition;
        Invoke("AllowLedgeGrab", .1f);
    }

    private void AllowLedgeGrab() => _canGrabLedge = true;

    void UpdateJumpVariables()
    {
        if (IsGrounded())
        {
            _coyoteTimeCounter = _coyoteTime;
            _airJumpCounter = 0;
            
        }
        else
        {
            _coyoteTimeCounter -= Time.deltaTime;
        }

        if (Input.GetButtonDown("Jump")) //set buffercounter to max when pressing jump
        {
            _jumpBufferCounter = _jumpBufferFrames;
        }
        else //decrease by 1 per frame while not inputting jump
        {
            _jumpBufferCounter--;
        }
    }

    private void Flip()
    {
        if (_isFacingRight && _horizontal < 0f || !_isFacingRight && _horizontal > 0f)
        {
            _isFacingRight = !_isFacingRight;
            _direction *= -1;
        }

        if(_isFacingRight)
        {
            _thingsToFlip.transform.localScale = new Vector3(-1f, 1f, 1f);
            _ownCollider.center = new Vector3(0.3937449f, _ownCollider.center.y, _ownCollider.center.z);
            _triggerCollider.center = new Vector3(0.3937449f, _ownCollider.center.y, _ownCollider.center.z);
            _ledgeCheck.transform.localPosition = new Vector3(1.78f, _ledgeCheck.transform.localPosition.y, _ledgeCheck.transform.localPosition.z);

        }
        else
        {
            _thingsToFlip.transform.localScale = new Vector3(1f, 1f, 1f);
            _ownCollider.center = new Vector3(-0.3937449f, _ownCollider.center.y, _ownCollider.center.z);
            _triggerCollider.center = new Vector3(-0.3937449f, _ownCollider.center.y, _ownCollider.center.z);
            _ledgeCheck.transform.localPosition = new Vector3(-1.78f, _ledgeCheck.transform.localPosition.y, _ledgeCheck.transform.localPosition.z);
        }
    }

    private void Move()
    {
        if(canMove)
        {
            if (rb3D.linearVelocity.y < 0)
            {
                rb3D.linearVelocity += Vector3.up * Physics.gravity.y * _fallGravity * Time.fixedDeltaTime;  //stronger force downwards potentially
            }
            if (rb3D.linearVelocity.y > 0)
            {
                rb3D.linearVelocity += Vector3.up * Physics.gravity.y * _fallGravity * Time.fixedDeltaTime;
            }

            //move towards desired velocity - allows push force to still be exerted
            Vector3 vel = rb3D.linearVelocity;
            float targetVelX = _horizontal * speed;
            vel.x = Mathf.MoveTowards(vel.x, targetVelX, 80f * Time.fixedDeltaTime);
            rb3D.linearVelocity = vel;
        }
        
    }

    private void Jump()
    {

        if (Input.GetButtonUp("Jump") && rb3D.linearVelocity.y > 0f) //This was causing issues with input, might add back later idk
        {
            rb3D.linearVelocity = new Vector3(rb3D.linearVelocity.x, rb3D.linearVelocity.y * 0.5f, 0);
        }



        if (_jumpBufferCounter > 0 && _coyoteTimeCounter > 0f)
        {
            rb3D.linearVelocity = new Vector3(rb3D.linearVelocity.x, jumpPower, 0);
            _jumpBufferCounter = 0; //consume the jump buffer
            _coyoteTimeCounter = 0;
        }
        else if (!IsGrounded() && _airJumpCounter < _maxAirJumps  && _jumpBufferCounter > 0)
        {
            if (_justGrappled)
            {
                rb3D.linearVelocity = new Vector3(rb3D.linearVelocity.x, jumpPower, 0);
                _justGrappled = false;
                _jumpBufferCounter = 0;
                return;
            }
            _airJumpCounter++;
            _dashed = false;
            _canDash = true;
            rb3D.linearVelocity = new Vector3(rb3D.linearVelocity.x, jumpPower, 0);
            _jumpBufferCounter = 0;
        }
    }

    private void DashInput()
    {
        if(Input.GetButtonDown("Dash"))
        {
            _dashBufferCounter = _dashBufferFrames;
        }
        else
        {
            _dashBufferCounter--;
        }
    }

    private void Dash()
    {

        if (IsGrounded() && !_dashing)
        {
            _dashed = false;
        }
        if (_dashBufferCounter > 0 && _canDash && !_dashed)
        {
            StartCoroutine(StartDash());
            _dashed = true;
        }
    }

    IEnumerator StartDash()
    {
        _canDash = false;
        _dashing = true;
        rb3D.useGravity = false;
        rb3D.linearVelocity = new Vector3(_direction * _dashSpeed, 0, 0);
        yield return new WaitForSeconds(_dashTime);
        rb3D.useGravity = true;
        _dashBufferCounter = 0; 
        _dashing = false;
        //_dashed = false;
        yield return new WaitForSeconds(_dashCD);
        _canDash = true;
    }

    public bool IsGrounded() //Technically a collision check?
    {
        Collider[] hits = Physics.OverlapSphere(groundCheck.position, 0.5f, groundLayer);
        return hits.Length > 0;
    }

    public void ResetAll()
    {
        StopAllCoroutines();
        rb3D.useGravity = true;
        rb3D.linearVelocity = Vector3.zero;
        _isFacingRight = true;
        _direction = 1; 
        _jumpBufferCounter = 0;
        _airJumpCounter = 0;
        _coyoteTimeCounter = 0;
        canMove = true;
        _canDash = true;
        _dashing = false;
        _dashed = false;
        transform.position = _startPosition;
    }

    public void SetJustGrappled(bool state)
    {
        _justGrappled = state;
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("LoadZone"))
        {
            if (g.room_loader.isLoadingRoom)
                return;

            LoadZone loadZone = collision.gameObject.GetComponent<LoadZone>();

            StartCoroutine(g.room_loader.LoadRoom(loadZone.roomToLoad, loadZone.newRoomSpawnPointIndex, loadZone.exitDirection));
        }

        if (collision.CompareTag("CameraZoom"))
        {
            cameraZoomed = true;
            camFollow.TargetOffset.z = Mathf.Lerp(camFollow.TargetOffset.z, -12f, Time.deltaTime * 5f);
        }
    }
}
