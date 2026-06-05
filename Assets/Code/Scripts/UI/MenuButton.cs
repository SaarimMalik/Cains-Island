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

        Global.Instance.sound_manager.PlaySFX(SFX.ButtonHover, false, 1f, 1f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        menu.SetHoveredButton(null);
    }
}