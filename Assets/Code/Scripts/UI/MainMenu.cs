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

    private void Start()
    {
        g = Global.Instance;

        g.sound_manager.PlayMusic(Music.MenuMusic, 1f, true);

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

            selectorOrigin.rectTransform.localPosition = selectedButton.transform.localPosition;
            selectorLeft.rectTransform.localPosition = new Vector2((-buttonTextWidth / 2f) - 30f, 40f);
            selectorRight.rectTransform.localPosition = new Vector2((buttonTextWidth / 2f) + 30f, -40f);

            selectorLeft.DOFade(1f, 0.25f).SetId("SelectorFade");
            selectorRight.DOFade(1f, 0.25f).SetId("SelectorFade");
        }
        else
        {
            DOTween.Kill("SelectorFade");

            selectorLeft.DOFade(0f, 0.25f).SetId("SelectorFade");
            selectorRight.DOFade(0f, 0.25f).SetId("SelectorFade");
        }
    }

    private void StartGame()
    {
        g.fromMenu = true;
        SceneManager.LoadScene("OnboardingScene 1");

        g.sound_manager.StopMusic();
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
