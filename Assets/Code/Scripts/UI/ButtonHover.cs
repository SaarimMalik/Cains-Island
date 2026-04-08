using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private TextMeshProUGUI _text;

    //Text Colours
    private Color _textHoverColour = new Color(1f, 1f, 1f, 1f);
    private Color _textNormalColour = new Color(0.254717f, 0.254717f, 0.254717f, 1f);

    [SerializeField] private float _hoverScaleMultiplier = 1.1f;
    private Vector2 _originalScale;
    private RectTransform _rectTransform;

    private void Start()
    {
        _text.color = _textNormalColour;
        _rectTransform = GetComponent<RectTransform>();

        _originalScale = _rectTransform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _text.color = _textHoverColour;

        _rectTransform.localScale = _originalScale * _hoverScaleMultiplier;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _text.color = _textNormalColour;

        _rectTransform.localScale = _originalScale;
    }   

}
