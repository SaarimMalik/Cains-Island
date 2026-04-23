using System.Collections;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.Animations.Rigging;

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

    public float ikWeight = 1f;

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

    //private void OnAnimatorIK(int layerIndex)
    //{
    //    if (layerIndex != 1) return;   // only run on Aim Layer

    //     calculate mouse world position on a plane at the player's Z depth
    //    Plane aimPlane = new Plane(Vector3.forward, transform.position);
    //    Ray mouseRay = Camera.main.ScreenPointToRay(Input.mousePosition);
    //    float distance;
    //    Vector3 mouseWorldPos = transform.position; // fallback
    //    if (aimPlane.Raycast(mouseRay, out distance))
    //    {
    //        mouseWorldPos = mouseRay.GetPoint(distance);
    //    }

    //     direction from gun to mouse in world space
    //    Vector3 aimDirection = (mouseWorldPos - gunAimPoint.position).normalized;

    //     calculate the rotation offset between gunAimPoint's forward and hand bone's forward
    //     this corrects for the gun not being aligned with the hand bone
    //    Quaternion gunToHandOffset = Quaternion.Inverse(gunAimPoint.rotation) *
    //                                  animator.GetBoneTransform(HumanBodyBones.RightHand).rotation;

    //     final hand rotation: look along aim direction, corrected by offset
    //    Quaternion targetRotation = Quaternion.LookRotation(aimDirection) * gunToHandOffset;

    //     elbow hint
    //    animator.SetIKHintPositionWeight(AvatarIKHint.RightElbow, ikWeight);
    //    animator.SetIKHintPosition(AvatarIKHint.RightElbow, hintTarget.position);

    //     right hand IK - rotation only, position driven by animation
    //    animator.SetIKPositionWeight(AvatarIKGoal.RightHand, ikWeight);
    //    animator.SetIKRotationWeight(AvatarIKGoal.RightHand, ikWeight);
    //    animator.SetIKRotation(AvatarIKGoal.RightHand, targetRotation);

    //    Vector3 handTargetPosition = gunAimPoint.position + aimDirection * 0.5f;
    //    animator.SetIKPosition(AvatarIKGoal.RightHand, handTargetPosition);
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
