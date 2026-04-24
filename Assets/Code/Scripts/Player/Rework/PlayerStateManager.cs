using System.Collections;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public class PlayerStateManager : MonoBehaviour
{
    Global g;
    public InputHandler inputHandler;

    //State Initialization
    private PlayerBaseState currentState;
    public PlayerIdleState idleState = new PlayerIdleState();
    public PlayerRunningState runningState = new PlayerRunningState();
    public PlayerAirborneState airborneState = new PlayerAirborneState();
    public PlayerDashingState dashingState = new PlayerDashingState();
    public PlayerGrapplingState grapplingState = new PlayerGrapplingState();

    public Rigidbody rb;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    public Weapon weapon;

    public Transform gunAimPoint;
    public MultiAimConstraint aimIK;

    public Transform aimTarget;

    public Animator animator;
    public float speed;
    public float dashSpeed;
    public float dashTime;
    public float dashCD;
    public bool canDash = true;
    public float jumpPower;
    public int airJumpCounter;
    public float fallGravity;
    public bool facingRight = true;
    public int direction = 1;
    public bool aiming = false;
    public bool canGrapple = false;

    public int hp = 100;
    public float stunTimer = 0f;

    private float iFrames = 0;

    public float ikWeight = 1f;
    public CapsuleCollider playerCollider;

    public LayerMask grappleLayer;

    [HideInInspector] public Vector3 grapplePoint;
 
    private void Start()
    {
        //rb = GetComponent<Rigidbody>();

        g = Global.Instance;
        //Set start state
        currentState = idleState;
        currentState.EnterState(this);
    }

    private void Update()
    {
        if (iFrames > 0)
            iFrames -= Time.deltaTime;

        if (stunTimer > 0f)
            stunTimer -= Time.deltaTime;

        CheckAiming();

        currentState.UpdateState(this);
        currentState.FixedUpdateState(this);

        g.ui_manager.playerHPSlider.value = hp;

    }

    public void HealPlayer(int health)
    {
        hp = g.math.CapInteger(hp + health, 0, 100);
    }
    public void DamagePlayer(int damage, Vector2 damageDirection)
    {
        if (iFrames > 0)
            return;

        hp -= damage;
        iFrames = 1f;


        if (hp <= 0)
        {
            g.game_manager.hitStun += 0.2f;

            hp = 0;
            //KillPlayer();
        }
        else
        {
            g.game_manager.hitStun += 0.1f;

            g.player_stateManager.rb.AddForce((Vector3)(damageDirection + Vector2.up).normalized * 750f);

            g.particle_manager.PlayParticleSystem(Particle.Alvar_TakeDamage, transform.position, transform.rotation);

            //if (iFrameVisualsRoutine != null)
              //  StopCoroutine(iFrameVisualsRoutine);

            //iFrameVisualsRoutine = StartCoroutine(IFrameVisuals(iFrames));
        }
    }


    public PlayerBaseState GetCurrentState()
    {
        return currentState;
    }

    public void SwitchState(PlayerBaseState nextState)
    {
        currentState.ExitState(this); //order of priority: perform cleanups of currentstate, change to the next state and then call the enterstate for that nextstate
        currentState = nextState;     
        nextState.EnterState(this);   
    }

    public void CheckFlip(float moveInput)
    {
        if (facingRight && moveInput < 0 || !facingRight && moveInput > 0)
        {
            facingRight = !facingRight;
            direction *= -1;
        }

        if (facingRight)
        {
            transform.rotation = Quaternion.Euler(0, 270, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 90, 0);
        }
    }

    void CheckAiming()
    {

        aiming = inputHandler.CheckAiming();

        if (aiming)
        {
            animator.SetLayerWeight(1, 1);
            aimIK.weight = 1;
        }
        else
        {
            animator.SetLayerWeight(1, 0);
            aimIK.weight = 0;
        }

        Plane aimPlane = new Plane(Vector3.forward, transform.position);
        Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        float distance;
        Vector3 mouseWorldPos = transform.position; // fallback
        if (aimPlane.Raycast(mouseRay, out distance))
        {
            mouseWorldPos = mouseRay.GetPoint(distance);
        }

        aimTarget.position = mouseWorldPos;

    }

    public void FlipDir()
    {
        facingRight = !facingRight;
    }

    public void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpPower, 0f);
        if((currentState == dashingState || currentState == airborneState) && airJumpCounter == 0)
        {
            StopCoroutine(DashCD());
            canDash = true;
        }
    }

    public void superJump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpPower * 2, 0f);
        if ((currentState == dashingState || currentState == airborneState) && airJumpCounter == 0)
        {
            StopCoroutine(DashCD());
            canDash = true;
        }
    }



    public bool GroundCheck()
    {
        Collider[] hits = Physics.OverlapSphere(groundCheck.position, 0.5f, groundLayer);
        return hits.Length > 0;
    }

    //----------HELPERS-------------
    public void ApplyJumpVel()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpPower, 0f);
    }

    private IEnumerator DashCD()
    {
        canDash = false;
        yield return new WaitForSeconds(dashCD);
        canDash = true;
    }

    public void StartDashCD()
    {
        StartCoroutine(DashCD());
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

        //if (collision.CompareTag("CameraZoom"))
        //{
        //    cameraZoomed = true;
        //    camFollow.TargetOffset.z = Mathf.Lerp(camFollow.TargetOffset.z, -12f, Time.deltaTime * 5f);
        //}
    }
}
