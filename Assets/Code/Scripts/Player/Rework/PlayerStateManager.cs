using UnityEngine;

public class PlayerStateManager : MonoBehaviour
{
    public InputHandler inputHandler;

    //State Initialization
    private PlayerBaseState currentState;
    public PlayerIdleState idleState = new PlayerIdleState();
    public PlayerRunningState runningState = new PlayerRunningState();
    public PlayerAirborneState airborneState = new PlayerAirborneState();

    [HideInInspector] public Rigidbody rb;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    public float speed;
    public float jumpPower;
    public int airJumpCounter;
    public float fallGravity;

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

    public void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpPower, 0f);
    }

    public bool GroundCheck()
    {
        Collider[] hits = Physics.OverlapSphere(groundCheck.position, 0.5f, groundLayer);
        return hits.Length > 0;
    }
}
