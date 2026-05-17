using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;
using System;

public class ButtonTextGlowOnHover : MonoBehaviour, IPointerDownHandler, IPointerExitHandler
{
    public TMP_Text buttonText;

    private void Start()
    {
        buttonText = transform.GetChild(1).GetComponent<TMP_Text>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        GlowButton();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        UnGlowButton();
    }

    private void GlowButton()
    {
        DOTween.Kill("GlowFade" + buttonText.text);

        buttonText.DOFade(1f, 0.125f).SetId("GlowFade" + buttonText.text);
    }

    private void UnGlowButton()
    {
        DOTween.Kill("GlowFade" + buttonText.text);

        buttonText.DOFade(0f, 0.125f).SetId("GlowFade" + buttonText.text);
    }
}