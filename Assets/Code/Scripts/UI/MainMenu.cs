using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    Global g;

    [SerializeField] private EventSystem eventSystem;

    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button storyButton;
    [SerializeField] private Button quitButton;
    private Button[] buttons;

    [SerializeField] private Image selectorOrigin;
    [SerializeField] private Image selectorLeft;
    [SerializeField] private Image selectorRight;
    private Button selectedButton;

    [SerializeField] private Camera menuCam;
    private Vector3 cameraOrigin;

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

        startButton.onClick.AddListener(StartGame);
        settingsButton.onClick.AddListener(Settings);
        storyButton.onClick.AddListener(Story);
        quitButton.onClick.AddListener(QuitGame);

        StartCoroutine(Test());
    }

    private IEnumerator Test()
    {


        yield return null;
    }

    public void SetHoveredButton(Button button)
    {
        selectedButton = button;

        if (selectedButton != null )
        {
            DOTween.Kill("SelectorFade");

            TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>();
            float buttonTextWidth = buttonText.renderedWidth;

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

            buttonText.fontSize = 90f;

            DOTween.To(() => buttonText.fontSize,
                x => buttonText.fontSize = x,
                120f,
                0.25f).SetId("FontFadeIn");

            oldButton = selectedButton;
        }
        else
        {
            DOTween.Kill("SelectorFade");

            TMP_Text buttonText = oldButton.GetComponentInChildren<TMP_Text>();

            selectorLeft.DOFade(0f, 0.25f).SetId("SelectorFade");
            selectorRight.DOFade(0f, 0.25f).SetId("SelectorFade");

            selectorLeft.transform.DOMove(oldButton.transform.position, 0.25f).SetId("SelectorFade");
            selectorRight.transform.DOMove(oldButton.transform.position, 0.25f).SetId("SelectorFade");

            selectorLeft.transform.DOScale(new Vector3(0, 0, 1), 0.25f).SetId("SelectorFade");
            selectorRight.transform.DOScale(new Vector3(0, 0, 1), 0.25f).SetId("SelectorFade");

            DOTween.To(() => buttonText.fontSize,
                x => buttonText.fontSize = x,
                90f,
                0.25f).SetId("FontFadeOut");
        }
    }

    private void StartGame()
    {
        g.fromMenu = true;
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
