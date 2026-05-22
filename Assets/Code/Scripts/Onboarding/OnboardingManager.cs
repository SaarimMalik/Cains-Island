using DG.Tweening;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

public enum OnboardingType
{
    None,
    Move,
    Jump,
    Interact,
    Melee,
    Shoot,
    Dash
}

public class OnboardingManager : MonoBehaviour
{
    Global g;

    private OnboardingType activeOnboardingType = OnboardingType.None;

    [Header("Scene objects:")]
    [SerializeField] private CustomPassVolume highlightsPassVolume;
    //private HighlightsMaskPass highlightsPass;
    [SerializeField] private NPC_Witch1 witch;
    [SerializeField] private Enemy flyingEnemy;

    [Header("Screen Cover Arrays:")]
    [SerializeField] private GameObject[] moveHighlights;
    [SerializeField] private GameObject[] jumpHighlights;
    [SerializeField] private GameObject[] interactHighlights;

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

        //highlightsPass = highlightsPassVolume.customPasses.Find(p => p is HighlightsMaskPass) as HighlightsMaskPass;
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
                case OnboardingType.Melee:
                    {
                        if (g.input.attack.GetDown() && g.player_stateManager.GroundCheck())
                        {
                            EndOnboarding();
                            g.player_stateManager.SwitchState(g.player_stateManager.attackOneState);
                        }

                        break;
                    }
                case OnboardingType.Shoot:
                    {
                        if (g.input.aim.Get())
                        {
                            g.ui_manager.onboardingText.text = "Shoot";
                            g.ui_manager.onboardingKey.sprite = m1Sprite;
                        }
                        else
                        {
                            g.ui_manager.onboardingText.text = "Aim";
                            g.ui_manager.onboardingKey.sprite = m2Sprite;
                        }

                        if (!flyingEnemy.gameObject.activeSelf)
                        {
                            EndOnboarding();
                        }

                        break;
                    }
                case OnboardingType.Dash:
                    {
                        if (g.input.dash.GetDown())
                        {
                            EndOnboarding();
                            g.player_stateManager.SwitchState(g.player_stateManager.dashingState);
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
                    StartOnboarding(type, "Move", "A    D", twoKeysSprite);

                    break;
                }
            case OnboardingType.Jump:
                {
                    StartOnboarding(type, "Jump", "<size=25>Space", largeKeySprite);

                    break;
                }
            case OnboardingType.Interact:
                {
                    StartOnboarding(type, "Interact", "E", smallKeySprite);

                    break;
                }
            case OnboardingType.Melee:
                {
                    StartOnboarding(type, "Melee", "", m1Sprite);

                    break;
                }
            case OnboardingType.Shoot:
                {
                    StartOnboarding(type, "Aim", "", m2Sprite);

                    break;
                }
            case OnboardingType.Dash:
                {
                    StartOnboarding(type, "Dash", "<size=25>Shift", largeKeySprite);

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

        DOTween.To(
            () => GetPass().intensity,
            x => GetPass().intensity = x,
            1f,
            0.5f
        ).SetId("OnboardingFade");
    }

    private HighlightsMaskPass GetPass()
    {
        return highlightsPassVolume.customPasses
            .OfType<HighlightsMaskPass>()
            .FirstOrDefault();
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

        DOTween.To(
            () => GetPass().intensity,
            x => GetPass().intensity = x,
            0f,
            0.5f
        ).SetId("OnboardingFade");
    }

    private void StopPlayer(bool stop)
    {
        g.player_inputHandler.inputDisabled = stop;
    }
}
