using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class HoverButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public MainMenu menu;

    public void OnPointerEnter(PointerEventData eventData)
    {
        Button button = GetComponent<Button>();

        menu.SetHoveredButton(button);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        menu.SetHoveredButton(null);
    }
}