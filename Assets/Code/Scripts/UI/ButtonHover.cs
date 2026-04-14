using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private enum ButtonType
    {
        Confirm,
        Neutral,
        Cancel
    }

    Global g;

    Button button;

    [Header("Button Settings")]
    [SerializeField] private ButtonType type;
    [SerializeField] private float _hoverScaleMultiplier = 1.1f;

    [Header("Button Text")]
    [SerializeField] TextMeshProUGUI _buttonText;
   

    private Vector2 _buttonOGSize;
    private RectTransform _rectTransform;

    private Color _textNormalColor = new Color(0.254717f, 0.254717f, 0.254717f, 1f);
    private Color _textHoverColor = new Color(1f, 1f, 1f, 1f);

    

    private bool isPointerDown = false;
    private bool pointerExited = false;

    private bool isPointerOver = false;
    private bool hasPlayedHoverSound = false;
    private bool wasInteractable = false;

    void Awake()
    {
        

        button = GetComponent<Button>();

        button.onClick.AddListener(OnPointerClick);
    }

    private void Start()
    {
        g = Global.Instance;

        _rectTransform = GetComponent<RectTransform>();
        _buttonOGSize = _rectTransform.localScale;
        if (_buttonText != null)
        {
            _buttonText.color = _textNormalColor;
        }
    }

    void OnEnable()
    {
        if (EventSystem.current.currentSelectedGameObject == gameObject)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        if (_buttonText != null)
        {
            _buttonText.color = _textNormalColor;
        }

        var selectable = button as Selectable;
        if (selectable != null)
        {
            selectable.OnDeselect(null);
        }
    }

    void Update()
    {
        if (button.interactable && !wasInteractable)
        {
            if (isPointerOver && !hasPlayedHoverSound)
            {
                g.sound_manager.PlaySFX(SFX.ButtonHover, false, 1f, 1f);
                hasPlayedHoverSound = true;
            }
        }

        wasInteractable = button.interactable;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerOver = true;

        _buttonText.color = _textHoverColor;
        _rectTransform.localScale = _buttonOGSize * _hoverScaleMultiplier;

        if (button.interactable && !hasPlayedHoverSound)
        {
            g.sound_manager.PlaySFX(SFX.ButtonHover, false, 1f, 1f);
            hasPlayedHoverSound = true;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPointerDown = true;
        pointerExited = false;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (isPointerDown)
        {
            pointerExited = true;
        }

        isPointerOver = false;
        hasPlayedHoverSound = false;

        _buttonText.color = _textNormalColor;
        _rectTransform.localScale = _buttonOGSize;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isPointerDown)
        {
            if (pointerExited)
            {
                var selectable = button as Selectable;
                if (selectable != null)
                {
                    selectable.OnDeselect(null);
                }
            }

            isPointerDown = false;
        }
    }

    public void OnPointerClick()
    {
        switch (type)
        {
            case ButtonType.Confirm:
                {
                   // g.sound_manager.PlaySFX(SFX.SelectButton, false, false, false, null, 0.15f, 1f);
                    break;
                }
            case ButtonType.Neutral:
                {
                   // g.sound_manager.PlaySFX(SFX.SelectButton, false, false, false, null, 0.15f, 1f);
                    break;
                }
            case ButtonType.Cancel:
                {
                   // g.sound_manager.PlaySFX(SFX.SelectButton, false, false, false, null, 0.15f, 1f);
                    break;
                }
        }

        EventSystem.current.SetSelectedGameObject(null);
    }

    private void OnDisable()
    {
        isPointerOver = false;
        hasPlayedHoverSound = false;
    }

}
