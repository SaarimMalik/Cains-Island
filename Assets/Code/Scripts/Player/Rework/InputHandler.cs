using System.Collections.Generic;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    enum InputAction
    {
        None,
        Move,
        Jump,
        Dash,
        Attack,
        Shoot,
        Push,
        Grapple,

    }

    private float horizontal;
    private bool aiming = false;

    Dictionary<InputAction, float> _inputBuffer = new Dictionary<InputAction, float>();

    [SerializeField] private float BUFFERWINDOW;

    void Start()
    {
        
    }

    void Update()
    {

        ReadContinuousInput();
        ReadBufferedInput();
        ExpireBuffer();
    }

    //-------READ INPUTS---------
    private void ReadContinuousInput()
    {
       
        horizontal = Input.GetAxisRaw("Horizontal");
        
        aiming = Input.GetMouseButton(1);
    }

    private void ReadBufferedInput()
    {
        if(Input.GetButtonDown("Jump"))
            _inputBuffer[InputAction.Jump] = Time.time;

        if(Input.GetButtonDown("Dash"))
            _inputBuffer[InputAction.Dash] = Time.time;
        
        if(Input.GetMouseButtonDown(0)) //left click to attack
            _inputBuffer[InputAction.Attack] = Time.time;
    }

    //--------HELPER METHODS--------

    private void ExpireBuffer()
    {
        List<InputAction> toRemove = new List<InputAction>();

        foreach(KeyValuePair<InputAction, float> entry in _inputBuffer) //loop through the dictionary and find expired buffers
        {
            if(Time.time - entry.Value > BUFFERWINDOW)
                toRemove.Add(entry.Key);
        }

        foreach(var key in toRemove)    //remove the expired buffers
            _inputBuffer.Remove(key);
    }

    private bool ConsumeInput(InputAction action)
    {
        if(_inputBuffer.ContainsKey(action))
        {
            _inputBuffer.Remove(action);
            return true;
        }
        else
        {
            return false;
        }
    }

    //------EXPORT INPUTS-------

    public float CheckMove()
    {
        return horizontal;
    }

    public bool CheckAim()
    {
        return aiming;
    }

    public bool CheckJump()
    {
        return ConsumeInput(InputAction.Jump);
    }

    public bool CheckDash()
    {
        return ConsumeInput(InputAction.Dash);
    }

    public bool CheckAttack()
    {
        return ConsumeInput(InputAction.Attack);
    }

    public bool CheckShoot()
    {
        return ConsumeInput(InputAction.Shoot);
    }
}
