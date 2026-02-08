using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem.LowLevel;

public class PlayerMovement : MonoBehaviour
{
    Global g;

    [Header("Components")]
    public SpriteRenderer sr;
    public Rigidbody2D rb;

    [Header("Movement")]
    [SerializeField] private float speed = 8f;
    private bool isFacingRight = true;
    private float horizontal;

    [Header("Jumping")]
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
    private float _gravity;

    void Awake()
    {
        g = Global.Instance;

        sr = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        _gravity = rb.gravityScale;
    }

    void Update()
    {
        //Debug.Log(g.cam.transform.position);

        horizontal = Input.GetAxisRaw("Horizontal");

        UpdateJumpVariables();

        if (_dashing) return;
        Flip();

        Move();

        Jump();

        StartDash();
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
        if (isFacingRight && horizontal < 0f || !isFacingRight && horizontal > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            //transform.localScale = localScale;

            sr.flipX = isFacingRight;
        }
    }

    private void Move()
    {
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
    }

    private void Jump()
    {


        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            _jumping = false;
        }

        if (!_jumping)
        {
            if (_jumpBufferCounter > 0 && _coyoteTimeCounter > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
                _jumping = true;
            }
            else if (!IsGrounded() && _airJumpCounter < _maxAirJumps && Input.GetButtonDown("Jump"))
            {
                _jumping = true;
                _airJumpCounter++;
                _dashed = false;
                _canDash = true;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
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
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(transform.localScale.x * _dashSpeed, 0);
        yield return new WaitForSeconds(_dashTime);
        rb.gravityScale = _gravity;
        _dashing = false;
        yield return new WaitForSeconds(_dashCD);
        _canDash = true;
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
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
