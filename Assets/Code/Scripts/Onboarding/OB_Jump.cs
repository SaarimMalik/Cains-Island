using DG.Tweening;
using UnityEngine;

public class OB_Jump : OnboardingPopup
{
    public override void ShowPopup()
    {
        DOTween.Kill("OnboardingFade");

        g.ui_manager.onboardingText.text = "Jump";
        g.ui_manager.onboardingIcon.sprite = g.ui_manager.xSprite;

        g.ui_manager.onboardingPopupBG.DOFade(1f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingIcon.DOFade(1f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingText.DOFade(1f, 0.5f).SetId("OnboardingFade");

        g.player_inputHandler.inputDisabled = true;
    }

    public override void WhileShowing()
    {
        if (g.input.jump.GetDown())
        {
            RemovePopup();
        }
    }

    public override void RemovePopup()
    {
        DOTween.Kill("OnboardingFade");

        g.ui_manager.onboardingPopupBG.DOFade(0f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingIcon.DOFade(0f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingText.DOFade(0f, 0.5f).SetId("OnboardingFade");

        hasShowed = true;
        lookingForInput = false;

        g.player_inputHandler.inputDisabled = false;

        g.player_stateManager.Jump();
    }
}
