using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if UNITY_EDITOR
using static UnityEditor.Experimental.GraphView.GraphView;
#endif

public class MainMenu : MonoBehaviour
{
    Global g;

    [SerializeField] private EventSystem eventSystem;

    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button storyButton;
    [SerializeField] private Button quitButton;
    private Button[] buttons;

    private TMP_Text[][] buttonTexts;

    [SerializeField] private Image selectorOrigin;
    [SerializeField] private Image selectorLeft;
    [SerializeField] private Image selectorRight;
    private Button selectedButton;

    [SerializeField] private Camera menuCam;
    private Vector3 cameraOrigin;

    [SerializeField] SpriteRenderer[] layers;
    [SerializeField] SpriteRenderer lightLayer;

    private Button oldButton;

    private void Start()
    {
        g = Global.Instance;

        cameraOrigin = menuCam.transform.position;

        buttons = new Button[4];
        buttons[0] = startButton;
        buttons[1] = settingsButton;
        buttons[2] = storyButton;
        buttons[3] = quitButton;

        buttonTexts = new TMP_Text[buttons.Length][];
        for (int i = 0; i < buttonTexts.Length; i++)
        {
            buttonTexts[i] = new TMP_Text[2];

            for (int j = 0; j < 2; j++)
            {
                buttonTexts[i][j] = buttons[i].transform.GetChild(j).GetComponent<TMP_Text>();
            }
        }

        startButton.onClick.AddListener(() => StartCoroutine(StartGame()));
        settingsButton.onClick.AddListener(Settings);
        storyButton.onClick.AddListener(Story);
        quitButton.onClick.AddListener(QuitGame);

        StartCoroutine(BackgroundColorCycle());
        StartCoroutine(LightFadeCycle());
    }

    private IEnumerator LightFadeCycle()
    {
        float fadeTime = 2f;

        while (true)
        {
            

            yield return new WaitForSeconds(fadeTime + 0.1f);
        }
    }

    private IEnumerator BackgroundColorCycle()
    {
        float multiplier = 1.5f;

        while (true)
        {
            foreach (SpriteRenderer layer in layers)
            {
                if (layer == lightLayer)
                {
                    if (lightLayer.color.a == 0.35f)
                    {
                        lightLayer.DOFade(0.15f, 0.9f * multiplier).SetEase(Ease.Linear);
                    }
                    else
                    {
                        lightLayer.DOFade(0.35f, 0.9f * multiplier).SetEase(Ease.Linear);
                    }
                }
                else
                {
                    if (layer.color.r == 0.8f)
                    {
                        layer.DOColor(new Color(1f, 1f, 0.8f, layer.color.a), 0.9f * multiplier).SetEase(Ease.Linear);
                    }
                    else
                    {
                        layer.DOColor(new Color(0.8f, 0.8f, 0.8f, layer.color.a), 0.9f * multiplier).SetEase(Ease.Linear);
                    }
                }

                yield return new WaitForSeconds((1f / 6f) * multiplier);
            }

            yield return new WaitForSeconds((1f / 6f) * multiplier);
        }
    }

    public void SetHoveredButton(Button button)
    {
        selectedButton = button;

        if (selectedButton != null )
        {
            DOTween.Kill("SelectorFade");

            TMP_Text buttonText1 = buttonTexts[Array.IndexOf(buttons, button)][0];
            TMP_Text buttonText2 = buttonTexts[Array.IndexOf(buttons, button)][1];
            float buttonTextWidth = buttonText1.renderedWidth;

            Vector2 leftTarget = new Vector2((-buttonTextWidth / 2f) - 60f, 60f);
            Vector2 rightTarget = new Vector2((buttonTextWidth / 2f) + 60f, -60f);

            selectorOrigin.transform.position = selectedButton.transform.position;
            selectorLeft.transform.position = selectedButton.transform.position;
            selectorRight.transform.position = selectedButton.transform.position;
            selectorLeft.transform.localScale = new Vector3(0, 0, 1);
            selectorRight.transform.localScale = new Vector3(0, 0, 1);

            selectorLeft.DOFade(1f, 0.25f).SetId("SelectorFade");
            selectorRight.DOFade(1f, 0.25f).SetId("SelectorFade");

            selectorLeft.rectTransform.DOLocalMove(leftTarget, 0.25f).SetId("SelectorFade");
            selectorRight.rectTransform.DOLocalMove(rightTarget, 0.25f).SetId("SelectorFade");

            selectorLeft.transform.DOScale(new Vector3(1, 1, 1), 0.25f).SetId("SelectorFade");
            selectorRight.transform.DOScale(new Vector3(1, 1, 1), 0.25f).SetId("SelectorFade");

            buttonText1.fontSize = 90f;
            buttonText2.fontSize = 90f;

            DOTween.To(() => buttonText1.fontSize,
                x => buttonText1.fontSize = x,
                120f,
                0.25f).SetId("FontFadeIn");
            DOTween.To(() => buttonText2.fontSize,
                x => buttonText2.fontSize = x,
                120f,
                0.25f).SetId("FontFadeIn");

            oldButton = selectedButton;
        }
        else
        {
            DOTween.Kill("SelectorFade");

            TMP_Text buttonText1 = buttonTexts[Array.IndexOf(buttons, oldButton)][0];
            TMP_Text buttonText2 = buttonTexts[Array.IndexOf(buttons, oldButton)][1];

            selectorLeft.DOFade(0f, 0.25f).SetId("SelectorFade");
            selectorRight.DOFade(0f, 0.25f).SetId("SelectorFade");

            selectorLeft.transform.DOMove(oldButton.transform.position, 0.25f).SetId("SelectorFade");
            selectorRight.transform.DOMove(oldButton.transform.position, 0.25f).SetId("SelectorFade");

            selectorLeft.transform.DOScale(new Vector3(0, 0, 1), 0.25f).SetId("SelectorFade");
            selectorRight.transform.DOScale(new Vector3(0, 0, 1), 0.25f).SetId("SelectorFade");

            DOTween.To(() => buttonText1.fontSize,
                x => buttonText1.fontSize = x,
                90f,
                0.25f).SetId("FontFadeOut");
            DOTween.To(() => buttonText2.fontSize,
                x => buttonText2.fontSize = x,
                90f,
                0.25f).SetId("FontFadeOut");
        }
    }

    private void GlowButton()
    {
        TMP_Text buttonText2 = buttonTexts[Array.IndexOf(buttons, selectedButton)][1];

        buttonText2.DOFade(1f, 0.125f).SetId("GlowFade");
    }

    private void ActivateButtons(bool activate)
    {
        foreach (Button button in buttons)
            button.interactable = activate;
    }

    private IEnumerator StartGame()
    {
        g.fromMenu = true;
        GlowButton();
        ActivateButtons(false);

        yield return new WaitForSeconds(0.125f);

        SceneManager.LoadScene("OnboardingScene 1");
        g.sound_manager.PlayMusic(Music.ExplorationMusic, 1f, true);
    }

    private void Settings()
    {

    }

    private void Story()
    {

    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void Update()
    {
        float x = (Mathf.Sin(Time.time * 0.4f) * 1f) + (Mathf.Cos(Time.time * 0.2f) * 0.5f);
        float y = (Mathf.Cos(Time.time * 0.2f) * 0.5f) + (Mathf.Sin(Time.time * 0.4f) * 1f);

        menuCam.transform.position = cameraOrigin + new Vector3(x, y);
    }
}
