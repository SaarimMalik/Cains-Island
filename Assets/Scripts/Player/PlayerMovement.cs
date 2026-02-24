using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem.LowLevel;

public class PlayerMovement : MonoBehaviour
{
    Global g;

    [Header("Components")]
    public SpriteRenderer spriteRenderer;
    //public Rigidbody2D rb2D;
    public Rigidbody rb3D;

    [Header("Input")]
    

    [Header("Movement")]
    [SerializeField] private float speed = 8f;
    private bool _isFacingRight = true;
    private int _direction = 1;
    private float _horizontal;

    [Header("Jumping")]
    [SerializeField] private float _fallGravity = 20f;
    [SerializeField] private float jumpPower = 20f;
    [SerializeField] private int _jumpBufferFrames;
    [SerializeField] private int _maxAirJumps;
    [SerializeField] private float _coyoteTime;
    private int _jumpBufferCounter = 0;
    private int _airJumpCounter = 0;
    private float _coyoteTimeCounter = 0f;
    private bool _jumping = false;

    [Header("GroundCheck")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [Header("Dashing")]
    [SerializeField] private float _dashSpeed;
    [SerializeField] private float _dashTime;
    [SerializeField] private float _dashCD;
    private bool _canDash = true;
    private bool _dashing = false;
    private bool _dashed = false;
    //private bool _gravity;

    void Awake()
    {
        g = Global.Instance;

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        rb3D = GetComponent<Rigidbody>();
    }

    void Start()
    {
        //_gravity = rb3D.useGravity;
    }

    void Update()
    {
        //Debug.Log(g.cam.transform.position);

        //read input

        _horizontal = Input.GetAxisRaw("Horizontal");

        UpdateJumpVariables();

        if (_dashing) return;
        Flip();

        

        Jump();

        StartDash();

    }

    private void FixedUpdate()
    {
        if (_dashing) return;
        Move();

    }

    void UpdateJumpVariables()
    {
        if (IsGrounded())
        {
            _jumping = false;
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

            spriteRenderer.flipX = _isFacingRight;
        }
    }

    private void Move()
    {
        //rb2D.linearVelocity = new Vector2(horizontal * speed, rb2D.linearVelocity.y);

        if(rb3D.linearVelocity.y < 0)
        {
            rb3D.linearVelocity += Vector3.up * Physics.gravity.y * _fallGravity * Time.fixedDeltaTime;
        }
        if(rb3D.linearVelocity.y > 0 && !Input.GetButton("Jump"))
        {
            rb3D.linearVelocity += Vector3.up * Physics.gravity.y * _fallGravity * Time.fixedDeltaTime;
        }

        rb3D.linearVelocity = new Vector3(_horizontal * speed, rb3D.linearVelocity.y, 0);
    }

    private void Jump()
    {


        if (Input.GetButtonUp("Jump") && rb3D.linearVelocity.y > 0f)
        {
            rb3D.linearVelocity = new Vector3(rb3D.linearVelocity.x, rb3D.linearVelocity.y * 0.5f, 0);
            _jumping = false;
        }

        if (!_jumping)
        {
            if (_jumpBufferCounter > 0 && _coyoteTimeCounter > 0f)
            {
                rb3D.linearVelocity = new Vector3(rb3D.linearVelocity.x, jumpPower, 0);
                _jumping = true;
            }
            else if (!IsGrounded() && _airJumpCounter < _maxAirJumps && Input.GetButtonDown("Jump"))
            {
                _jumping = true;
                _airJumpCounter++;
                _dashed = false;
                _canDash = true;
                rb3D.linearVelocity = new Vector3(rb3D.linearVelocity.x, jumpPower, 0);
            }
        }

    }

    private void StartDash()
    {
        if (Input.GetButtonDown("Dash") && _canDash && !_dashed)
        {
            StartCoroutine(Dash());
            _dashed = true;
        }

        if (IsGrounded())
        {
            _dashed = false;
        }
    }

    IEnumerator Dash()
    {
        _canDash = false;
        _dashing = true;
        rb3D.useGravity = false;
        rb3D.linearVelocity = new Vector3(_direction * _dashSpeed, 0, 0);
        yield return new WaitForSeconds(_dashTime);
        rb3D.useGravity = true;
        _dashing = false;
        yield return new WaitForSeconds(_dashCD);
        _canDash = true;
    }

    private bool IsGrounded()
    {
        //return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
        return Physics.Raycast(groundCheck.position, Vector3.down, 0.2f, groundLayer);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("LoadZone"))
        {
            if (g.room_loader.isLoadingRoom)
                return;

            LoadZone loadZone = collision.gameObject.GetComponent<LoadZone>();

            StartCoroutine(g.room_loader.LoadRoom(loadZone.roomToLoad.name, loadZone.newRoomSpawnPointIndex, loadZone.exitDirection));
        }
    }
}
