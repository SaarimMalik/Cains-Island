using DG.Tweening;
using JetBrains.Annotations;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public enum OnboardingType
{
    None,
    Move,
    Jump,
    Interact,
    Melee,
    Shoot,
    Dash,
    Grapple,
    Heal,
    DoubleJump
}

public class OnboardingManager : MonoBehaviour
{
    Global g;

    private OnboardingType activeOnboardingType = OnboardingType.None;

    private float jumpHoldTimer = 0;
    private bool doneMeleeTutorial = false;
    private bool couldGrapple = false;

    private bool grapplePressBuffered;
    private bool grappleWasHeldLastFrame;
    private bool grappleTutorialCompleted = false;

    [Header("Scene objects:")]
    [SerializeField] private CustomPassVolume highlightsPassVolume;
    //private HighlightsMaskPass highlightsPass;
    [SerializeField] private NPC_Witch1 witch;
    [SerializeField] private Enemy flyingEnemy;
    [SerializeField] private Enemy groundEnemy;
    [SerializeField] private GameObject grappleTutorial;
    [SerializeField] private MagicCircle mc;
    [SerializeField] private GameObject blocker;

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

    [Header("UI Fonts:")]
    [SerializeField] private TMP_FontAsset regularTutorialFont;
    [SerializeField] private TMP_FontAsset specialTutorialFont;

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

        if (!g.hasDoneGrappleTutorial)
        {
            grappleTutorial.gameObject.SetActive(true);
        }

        if (!g.hasDoneGrappleTutorial && !g.player_stateManager.hookDisabled)
        {
            blocker.SetActive(true);
        }
        else
        {
            blocker.SetActive(false);
        }

        //highlightsPass = highlightsPassVolume.customPasses.Find(p => p is HighlightsMaskPass) as HighlightsMaskPass;

        mc.SpawnCircle(false);
    }

    private void ResetGrappleTutorialState()
    {
        grapplePressBuffered = false;
        grappleWasHeldLastFrame = false;
    }

    void Update()
    {
        if (!groundEnemy.gameObject.activeSelf && doneMeleeTutorial)
        {
            doneMeleeTutorial = false;
            SendSignal(OnboardingType.Shoot);
        }

        if (!g.hasSeenHealTutorial && g.player_stateManager.healBar >= 100)
        {
            SendSignal(OnboardingType.Heal);
        }

        if (activeOnboardingType != OnboardingType.None)
        {
            switch (activeOnboardingType)
            {
                case OnboardingType.Move:
                    {
                        g.ui_manager.onboardingKeyText.font = regularTutorialFont;
                        if (g.input.move.rawX != 0)
                        {
                            EndOnboarding();
                        }

                        break;
                    }
                case OnboardingType.Jump:
                    {
                        g.ui_manager.onboardingKeyText.font = regularTutorialFont;
                        if (g.input.jump.GetDown())
                        {
                            EndOnboarding();
                            g.player_stateManager.Jump();

                            g.ui_manager.doubleJumpText.DOFade(1f, 1f).SetDelay(0.5f).OnComplete(() =>
                            {
                                g.ui_manager.doubleJumpText.DOFade(0f, 1f).SetDelay(1f);
                            });
                        }

                        break;
                    }
                case OnboardingType.Interact:
                    {
                        g.ui_manager.onboardingKeyText.font = regularTutorialFont;
                        if (g.input.interact.GetDown())
                        {
                            EndOnboarding();
                            witch.OnInteract();
                        }

                        break;
                    }
                case OnboardingType.Melee:
                    {
                        g.ui_manager.onboardingKeyText.font = regularTutorialFont;
                        if (g.input.attack.GetDown() && g.player_stateManager.GroundCheck())
                        {
                            EndOnboarding();
                            g.player_stateManager.SwitchState(g.player_stateManager.attackOneState);

                            doneMeleeTutorial = true;
                        }

                        break;
                    }
                case OnboardingType.Shoot:
                    {
                        g.ui_manager.onboardingKeyText.font = regularTutorialFont;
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
                            g.player_stateManager.SwitchState(g.player_stateManager.idleState);
                            g.input.move.SetDisabled(false);
                            g.input.jump.SetDisabled(false);
                            g.input.dash.SetDisabled(false);

                            mc.DespawnCircle(true);
                        }

                        break;
                    }
                case OnboardingType.Dash:
                    {
                        g.ui_manager.onboardingKeyText.font = regularTutorialFont;
                        if (g.input.jump.Get() && jumpHoldTimer < g.player_stateManager.stats.jumpHoldTime + 0.1f)
                        {
                            g.input.move.SetDisabled(true);
                            g.input.aim.SetDisabled(true);
                            g.input.attack.SetDisabled(true);
                            g.input.dash.SetDisabled(true);
                            g.player_inputHandler.inputDisabled = false;
                            g.player_stateManager.aiming = false;
                            g.player_stateManager.SwitchState(g.player_stateManager.airborneState);

                            g.player_stateManager.Jump();

                            jumpHoldTimer += Time.deltaTime;
                            Time.timeScale = 1;
                        }
                        else if (jumpHoldTimer >= g.player_stateManager.stats.jumpHoldTime)
                        {
                            g.player_stateManager.FreezePlayer();
                            Time.timeScale = 0;

                            g.ui_manager.onboardingText.text = "Dash";
                            g.ui_manager.onboardingKeyText.text = "<size=25>Shift";

                            g.input.dash.SetDisabled(false);

                            if (g.input.dash.GetDown())
                            {
                                g.player_stateManager.UnfreezePlayer();
                                EndOnboarding();
                                g.player_stateManager.SwitchState(g.player_stateManager.dashingState);
                                Time.timeScale = 1;

                                g.input.move.SetDisabled(false);
                                g.input.aim.SetDisabled(false);
                                g.input.attack.SetDisabled(false);
                            }
                        }
                        else
                        {
                            g.ui_manager.onboardingKeyText.font = regularTutorialFont;
                            g.player_stateManager.FreezePlayer();

                            if (!g.player_stateManager.GroundCheck())
                                g.player_stateManager.SwitchState(g.player_stateManager.airborneState);

                            jumpHoldTimer = 0;
                            Time.timeScale = 1;
                        }

                        break;
                    }
                case OnboardingType.Grapple:
                    {
                        g.player_inputHandler.inputDisabled = false;
                        g.input.move.SetDisabled(true);
                        g.input.jump.SetDisabled(true);
                        g.input.dash.SetDisabled(true);

                        bool grappleHeld = g.input.grapple.Get();
                        bool grapplePressedThisFrame = grappleHeld && !grappleWasHeldLastFrame;
                        grappleWasHeldLastFrame = grappleHeld;

                        if (grapplePressedThisFrame)
                        {
                            grapplePressBuffered = true;
                        }

                        if (g.player_stateManager.weapon.grappleMode)
                        {
                            if (g.input.aim.Get())
                            {
                                blocker.SetActive(false);

                                g.ui_manager.onboardingKeyText.font = regularTutorialFont;
                                g.ui_manager.onboardingText.text = "Shoot";
                                g.ui_manager.onboardingKeyText.text = "";
                                g.ui_manager.onboardingKey.sprite = m1Sprite;
                            }
                            else
                            {
                                g.ui_manager.onboardingKeyText.font = regularTutorialFont;
                                g.ui_manager.onboardingText.text = "Aim";
                                g.ui_manager.onboardingKeyText.text = "";
                                g.ui_manager.onboardingKey.sprite = m2Sprite;
                            }

                            if (g.player_stateManager.canGrapple)
                            {
                                couldGrapple = true;

                                g.ui_manager.onboardingKeyText.font = specialTutorialFont;
                                g.ui_manager.onboardingText.text = "Grapple";
                                g.ui_manager.onboardingKeyText.text = "Q";
                                g.ui_manager.onboardingKey.sprite = smallKeySprite;

                                if (g.input.grapple.GetDown())
                                {
                                    grappleTutorialCompleted = true;
                                    EndOnboarding();
                                    ResetGrappleTutorialState();

                                    g.input.move.SetDisabled(false);
                                    g.input.jump.SetDisabled(false);
                                    g.input.dash.SetDisabled(false);

                                    g.hasDoneGrappleTutorial = true;

                                    return;
                                }
                            }
                            else
                            {
                                couldGrapple = false;
                            }
                        }

                        break;
                    }
                case OnboardingType.Heal:
                    {
                        g.ui_manager.onboardingKeyText.font = regularTutorialFont;
                        if (g.input.heal.GetDown())
                        {
                            EndOnboarding();
                            g.player_stateManager.UseHealBar();

                            g.player_stateManager.SwitchState(g.player_stateManager.idleState);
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

                    g.player_stateManager.SwitchState(g.player_stateManager.tutorialState);
                    g.player_inputHandler.inputDisabled = false;
                    g.input.move.SetDisabled(true);
                    g.input.jump.SetDisabled(true);
                    g.input.dash.SetDisabled(true);

                    break;
                }
            case OnboardingType.Dash:
                {
                    StartOnboarding(type, "Hold jump", "<size=25>Space", largeKeySprite);

                    break;
                }
            case OnboardingType.Grapple:
                {
                    if (g.player_stateManager.hookDisabled)
                        return;

                    StartOnboarding(type, "Switch gun", "2", smallKeySprite);
                    ResetGrappleTutorialState();


                    break;
                }
            case OnboardingType.Heal:
                {
                    StartOnboarding(type, "Heal", "1", smallKeySprite);
                    g.hasSeenHealTutorial = true;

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
