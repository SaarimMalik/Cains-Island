using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public enum OnboardingType
{
    None,
    Move,
    Jump,
    Interact,
    Melee,
    Shoot
}

public class OnboardingManager : MonoBehaviour
{
    Global g;

    private OnboardingType activeOnboardingType = OnboardingType.None;

    [Header("Scene objects:")]
    [SerializeField] private NPC_Witch1 witch;

    [Header("UI Sprites:")]
    [SerializeField] private Sprite smallKeySprite;
    [SerializeField] private Sprite largeKeySprite;
    [SerializeField] private Sprite twoKeysSprite;
    [SerializeField] private Sprite m1Sprite;
    [SerializeField] private Sprite m2Sprite;

    void Start()
    {
        if (Global.initialized)
        {
            g = Global.Instance;
        }
        else
        {
            this.enabled = false;
            return;
        }
    }

    void Update()
    {
        if (activeOnboardingType != OnboardingType.None)
        {
            switch (activeOnboardingType)
            {
                case OnboardingType.Move:
                    {
                        if (g.input.move.rawX != 0)
                        {
                            EndOnboarding();
                        }

                        break;
                    }
                case OnboardingType.Jump:
                    {
                        if (g.input.jump.GetDown())
                        {
                            EndOnboarding();
                            g.player_stateManager.Jump();
                        }

                        break;
                    }
                case OnboardingType.Interact:
                    {
                        if (g.input.interact.GetDown())
                        {
                            EndOnboarding();
                            witch.OnInteract();
                        }

                        break;
                    }
            }
        }
    }

    public void SendSignal(OnboardingType type)
    {
        switch (type)
        {
            case OnboardingType.Move:
                {
                    StartOnboarding(type, "Move", "A   D", twoKeysSprite);

                    break;
                }
            case OnboardingType.Jump:
                {
                    StartOnboarding(type, "Jump", "<size=35>Space", largeKeySprite);

                    break;
                }
            case OnboardingType.Interact:
                {
                    StartOnboarding(type, "Interact", "E", smallKeySprite);

                    break;
                }
        }
    }

    private void StartOnboarding(OnboardingType type, string text, string key, Sprite keySprite)
    {
        StopPlayer(true);
        activeOnboardingType = type;

        DOTween.Kill("OnboardingFade");

        g.ui_manager.onboardingText.text = text;
        g.ui_manager.onboardingKeyText.text = key;
        g.ui_manager.onboardingKey.sprite = keySprite;

        g.ui_manager.onboardingPopupBG.DOFade(1f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingKey.DOFade(1f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingKeyText.DOFade(1f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingText.DOFade(1f, 0.5f).SetId("OnboardingFade");
    }

    private void EndOnboarding()
    {
        StopPlayer(false);
        activeOnboardingType = OnboardingType.None;

        DOTween.Kill("OnboardingFade");

        g.ui_manager.onboardingPopupBG.DOFade(0f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingKey.DOFade(0f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingKeyText.DOFade(0f, 0.5f).SetId("OnboardingFade");
        g.ui_manager.onboardingText.DOFade(0f, 0.5f).SetId("OnboardingFade");
    }

    private void StopPlayer(bool stop)
    {
        g.player_inputHandler.inputDisabled = stop;
    }
}
