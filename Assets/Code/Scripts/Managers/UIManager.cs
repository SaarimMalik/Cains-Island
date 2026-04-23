using DG.Tweening;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    Global g;

    public Canvas playerUICanvas;
    public GameObject menuCanvas;
    public EventSystem eventSystem;

    [SerializeField] private GameObject _pauseRoot;
    [SerializeField] private GameObject _HUD;

    [Header("Player:")]
    public Slider playerHPSlider;
    //public TMP_Text playerHPText;

    [Header("Screen Effects:")]
    public Image blackFadeImage;

    [Header("Boss UI:")]
    public Image bossBarParent;
    public Slider bossBar;
    public Image bossBarBG;
    public Image bossBarFill;
    public TMP_Text bossName;
    public TMP_Text bossIntroName;

    [Header("Quest UI:")]
    public TMP_Text interactPopup;

    [Header("Debug:")]
    public Button playTrack1Test;
    public Button playTrack2Test;
    public Button playSFXTest;

    void Awake()
    {
        g = Global.Instance;
    }

    private void Start()
    {
        playTrack1Test.onClick.AddListener(PlayTrack1Test);
        playTrack2Test.onClick.AddListener(PlayTrack2Test);
        playSFXTest.onClick.AddListener(PlaySFXTest);
    }

    private void PlayTrack1Test()
    {
        g.sound_manager.PlayMusic(Music.TestTrack1, 1f, true);
    }

    private void PlayTrack2Test()
    {
        g.sound_manager.PlayMusic(Music.TestTrack2, 1f, true);
    }

    private void PlaySFXTest()
    {
        g.sound_manager.PlaySFX(SFX.TestSFX, false, 1f, 1f);
    }

    public void FadeInBossBar()
    {
        float fadeDuration = 1f;

        bossBar.value = 0f;

        DOTween.To(() => bossBar.value, x => bossBar.value = x, 1f, fadeDuration);

        bossBarBG.DOFade(1f, fadeDuration);
        bossBarFill.DOFade(1f, fadeDuration);

        bossName.DOFade(1f, fadeDuration);
    }

    public void FadeInBossName()
    {
        bossIntroName.DOFade(1f, 1f).OnComplete(() =>
        {
            bossIntroName.DOFade(0f, 1f).SetDelay(3f);
        });
    }

    void Update()
    {
        
    }

    public void ToggleHud(bool toggleValue)
    {
        _HUD.SetActive(toggleValue);
    }
    public void TogglePauseMenu(bool pauseState)
    {
        _pauseRoot.SetActive(pauseState);
        _HUD.SetActive(!pauseState);
    }

    public void OpenPanel(GameObject paneltToOpen)
    {

        _pauseRoot.SetActive(false); //disable the main pause menu 
        paneltToOpen.SetActive(true);   //enable the menu you're trying to open
    }

    public void ClosePanel(GameObject panelToClose)
    {
        _pauseRoot.SetActive(true);
        panelToClose.SetActive(false);
    }

    
}
