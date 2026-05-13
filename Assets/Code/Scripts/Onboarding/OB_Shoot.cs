using DG.Tweening;
using UnityEngine;

public class OB_Shoot : OnboardingPopup
{
    public override void ShowPopup()
    {
        DOTween.Kill("OnboardingFade");

        g.ui_manager.onboardingText.text = "Aim";
        g.ui_manager.onboardingIcon.sprite = g.ui_manager.lTriggerSprite;

        g.ui_manager.onboardingPopupBG.DOFade(1f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingIcon.DOFade(1f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingText.DOFade(1f, 0.5f).SetId("OnboardingFade");

        g.player_inputHandler.inputDisabled = true;
    }

    public override void WhileShowing()
    {
        if (g.input.attack.Get() && g.input.aim.Get())
        {
            RemovePopup();
        }
        else if (g.input.aim.Get())
        {
            g.ui_manager.onboardingText.text = "Shoot";
            g.ui_manager.onboardingIcon.sprite = g.ui_manager.rTriggerSprite;

            g.player_stateManager.aimIK.weight = 1f;
            g.player_stateManager.aimTarget.transform.position = g.player.transform.position + new Vector3(10f, 0);
        }
        else
        {
            g.ui_manager.onboardingText.text = "Aim";
            g.ui_manager.onboardingIcon.sprite = g.ui_manager.lTriggerSprite;

            g.player_stateManager.aimIK.weight = 0f;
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
    }
}
