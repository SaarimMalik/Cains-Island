using UnityEngine;
using UnityEngine.InputSystem;

public class CInput : MonoBehaviour
{
    Global g;

    PlayerInput input;

    public bool onController;

    public IVector2 move;
    public IVector2 look;

    public IButton aim;
    public IButton jump;
    public IButton jumpHold;
    public IButton dash;
    public IButton push;
    public IButton grapple;
    public IButton fireMode;
    public IButton attack;
    public IButton interact;
    public IButton heal;

    public IButton esc;

    void Awake()
    {
        g = Global.Instance;

        input = GetComponent<PlayerInput>();

        input.onActionTriggered += OnActionTriggered;
    }

    private void OnDestroy()
    {
        input.onActionTriggered -= OnActionTriggered;
    }

    void Update()
    {
        onController = input.currentControlScheme == "Gamepad";
    }

    void LateUpdate()
    {
        aim.Clear();
        jump.Clear();
        dash.Clear();
        push.Clear();
        grapple.Clear();
        fireMode.Clear();
        attack.Clear();
        interact.Clear();
        esc.Clear();
        heal.Clear();
    }

    private void UpdateButtonState(IButton button, InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            button.get = true;
        }

        if (ctx.started)
        {
            button.down = true;
        }

        if (ctx.canceled)
        {
            button.get = false;
            button.up = true;
        }
    }

    

    private void OnActionTriggered(InputAction.CallbackContext ctx)
    {
        switch (ctx.action.name)
        {
            case "Move":
                {
                    Vector2 vec = ctx.ReadValue<Vector2>();
                    move.x = vec.x;
                    move.y = vec.y;

                    if (vec.x > 0)
                        move.rawX = 1f;
                    else if (vec.x < 0)
                        move.rawX = -1f;
                    else
                        move.rawX = 0f;

                    if (vec.y > 0)
                        move.rawY = 1f;
                    else if (vec.y < 0)
                        move.rawY = -1f;
                    else
                        move.rawY = 0f;

                    if (move.disabled)
                    {
                        move.x = 0f;
                        move.y = 0f;
                        move.rawX = 0;
                        move.rawY = 0;
                    }

                    break;
                }
            case "Look":
                {
                    Vector2 vec = ctx.ReadValue<Vector2>();
                    look.x = vec.x;
                    look.y = vec.y;

                    if (vec.x > 0)
                        look.rawX = 1f;
                    else if (vec.x < 0)
                        look.rawX = -1f;
                    else
                        look.rawX = 0f;

                    if (vec.y > 0)
                        look.rawY = 1f;
                    else if (vec.y < 0)
                        look.rawY = -1f;
                    else
                        look.rawY = 0f;

                    if (look.disabled)
                    {
                        look.x = 0f;
                        look.y = 0f;
                        look.rawX = 0;
                        look.rawY = 0;
                    }

                    break;
                }
            case "Aim":
                {
                    UpdateButtonState(aim, ctx);

                    break;
                }
            case "Jump":
                {
                    UpdateButtonState(jump, ctx);

                    break;
                }
            case "Dash":
                {
                    UpdateButtonState(dash, ctx);

                    break;
                }
            case "Push":
                {
                    UpdateButtonState(push, ctx);

                    break;
                }
            case "Grapple":
                {
                    UpdateButtonState(grapple, ctx);

                    break;
                }
            case "FireMode":
                {
                    UpdateButtonState(fireMode, ctx);

                    break;
                }
            case "Attack":
                {
                    UpdateButtonState(attack, ctx);

                    break;
                }
            case "Interact":
                {
                    UpdateButtonState(interact, ctx);

                    break;
                }
            case "Esc":
                {
                    UpdateButtonState(esc, ctx);

                    break;
                }
            case "Heal":
                {
                    UpdateButtonState(heal, ctx);

                    break;
                }
        }
    }
}

[System.Serializable]
public class IButton
{
    public bool down;
    public bool get;
    public bool up;

    public bool disabled;

    public void Clear()
    {
        down = false;
        up = false;
    }

    public bool GetDown()
    {
        return disabled ? false : down;
    }

    public bool Get()
    {
        return disabled ? false : get;
    }

    public bool GetUp()
    {
        return disabled ? false : up;
    }

    public void SetDisabled(bool disable)
    {
        disabled = disable;
    }
}

[System.Serializable]
public class IVector2
{
    public float x;
    public float y;

    public float rawX;
    public float rawY;

    public bool disabled;

    public void SetDisabled(bool disable)
    {
        disabled = disable;
    }
}
