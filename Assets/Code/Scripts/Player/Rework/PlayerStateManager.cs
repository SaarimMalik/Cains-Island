using UnityEngine;

public class PlayerStateManager : MonoBehaviour
{
    public InputHandler inputHandler;

    //State Initialization
    private PlayerBaseState currentState;
    public PlayerIdleState idleState = new PlayerIdleState();
    public PlayerRunningState runningState = new PlayerRunningState();

    [HideInInspector] public Rigidbody rb;

    public float speed;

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
}
