using System.Collections;
using System.Linq.Expressions;
using UnityEngine;

public class PlayerStateManager : MonoBehaviour
{
    public InputHandler inputHandler;

    //State Initialization
    private PlayerBaseState currentState;
    public PlayerIdleState idleState = new PlayerIdleState();
    public PlayerRunningState runningState = new PlayerRunningState();
    public PlayerAirborneState airborneState = new PlayerAirborneState();
    public PlayerDashingState dashingState = new PlayerDashingState();

    [HideInInspector] public Rigidbody rb;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    public Transform IKtarget;
    public Transform hintTarget;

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

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        //Set start state
        currentState = idleState;
        currentState.EnterState(this);
    }

    private void Update()
    {
        
        currentState.UpdateState(this);

        CheckAiming();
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
        if(facingRight && moveInput < 0 || !facingRight && moveInput > 0)
        {
            facingRight = !facingRight;
            direction *= -1;
        }

        if (facingRight)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
    }

    void CheckAiming()
    {
        if(inputHandler.CheckAiming())
        {
            animator.SetLayerWeight(1, 1);
        }
        else
        {
            //animator.SetLayerWeight(1, 0);
        }
        
    }

    //private void OnAnimatorIK(int layerIndex)
    //{

        
    //    animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, 1f);
    //    animator.SetIKPositionWeight(AvatarIKGoal.RightHand, 1f);

    //    animator.SetIKRotationWeight(AvatarIKGoal.RightHand, 0.5f);


    //    animator.SetIKHintPosition(AvatarIKHint.RightElbow, hintTarget.position);
    //    animator.SetIKRotation(AvatarIKGoal.RightHand, IKtarget.rotation);
    //    animator.SetIKPosition(AvatarIKGoal.RightHand, IKtarget.position);
    //}

    public void FlipDir()
    {
        facingRight = !facingRight;
    }

    public void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpPower, 0f);
        if((currentState == dashingState || currentState == airborneState) && airJumpCounter < 1)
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
}
