using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    enum InputAction
    {
        None,
        Move,
        Aiming,
        Jump,
        Dash,
        Attack,
        Push,
        Grapple,
        ToggleFireMode
    }

    private float horizontal;
    private float vertical;
    private bool aiming = false;
    public bool inputDisabled = false;

    Dictionary<InputAction, float> _inputBuffer = new Dictionary<InputAction, float>();

    [SerializeField] private float BUFFERWINDOW;

    void Start()
    {
        
    }

    void Update()
    {
        if(!inputDisabled)
        {
            ReadContinuousInput();
            ReadBufferedInput();
            ExpireBuffer();
        }
    }

    //-------READ INPUTS---------
    private void ReadContinuousInput()
    {
       
        horizontal = Input.GetAxisRaw("Horizontal");

        vertical = Input.GetAxisRaw("Vertical");

        aiming = Input.GetButton("Aim");
    }

    private void ReadBufferedInput()
    {
        if (Input.GetButtonDown("Jump"))
            _inputBuffer[InputAction.Jump] = Time.time;

        if(Input.GetButtonDown("Dash"))
            _inputBuffer[InputAction.Dash] = Time.time;
        
        if(Input.GetButtonDown("Attack")) //left click to attack
            _inputBuffer[InputAction.Attack] = Time.time;

        if(Input.GetButtonDown("Push"))
            _inputBuffer[InputAction.Push] = Time.time;

        if(Input.GetButtonDown("Grapple"))
            _inputBuffer[InputAction.Grapple] = Time.time;

        if(Input.GetButtonDown("ToggleFireMode"))
            _inputBuffer[InputAction.ToggleFireMode] = Time.time;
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

    public bool CheckAiming()
    {
        return aiming;
    }

    public float CheckTownMoveVertical()
    {
        return vertical;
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

    public bool CheckPush()
    {
        return ConsumeInput(InputAction.Push);
    }

    public bool CheckGrapple()
    {
        return ConsumeInput(InputAction.Grapple);
    }

    public bool CheckFireMode()
    {
        return ConsumeInput(InputAction.ToggleFireMode);
    }

}
