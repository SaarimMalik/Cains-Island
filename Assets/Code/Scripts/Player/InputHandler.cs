using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    Global g;

    enum InputAction
    {
        None,
        Move,
        Aiming,
        Jump,
        Dash,
        Attack,
        Melee,
        Push,
        Grapple,
        ToggleFireMode,
        Heal
    }

    private float horizontal;
    private float vertical;
    private bool aiming = false;
    public bool inputDisabled = false;

    Dictionary<InputAction, float> _inputBuffer = new Dictionary<InputAction, float>();

    [SerializeField] private float BUFFERWINDOW;

    void Awake()
    {
        g = Global.Instance;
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
        horizontal = g.input.move.rawX;

        vertical = g.input.move.rawY;

        aiming = g.input.aim.Get();
    }

    private void ReadBufferedInput()
    {
        if (g.input.jump.GetDown())
            _inputBuffer[InputAction.Jump] = Time.time;

        if(g.input.dash.GetDown())
            _inputBuffer[InputAction.Dash] = Time.time;
        
        if(g.input.attack.GetDown()) //left click to attack
            _inputBuffer[InputAction.Attack] = Time.time;

        if (g.input.melee.GetDown())
            _inputBuffer[InputAction.Melee] = Time.time;

        if (g.input.push.GetDown())
            _inputBuffer[InputAction.Push] = Time.time;

        if(g.input.grapple.GetDown())
            _inputBuffer[InputAction.Grapple] = Time.time;

        if(g.input.fireMode.GetDown())
            _inputBuffer[InputAction.ToggleFireMode] = Time.time;

        if(g.input.heal.GetDown())
            _inputBuffer[InputAction.Heal] = Time.time;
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
        if(inputDisabled)
        {
            return 0f;
        }
        else
        {
            return horizontal;
        }
    }

    public bool CheckAiming()
    {
        return aiming;
    }

    public float CheckTownMoveVertical()
    {
        if (inputDisabled)
        {
            return 0f;
        }
        else
        {
            return vertical;
        }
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

    public bool CheckMelee()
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

    public bool CheckHeal()
    {
        return ConsumeInput(InputAction.Heal);
    }
}
