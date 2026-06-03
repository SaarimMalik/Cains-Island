using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[System.Serializable]
public class DialogueArgs
{
    public string name;
    public string message;
    public Sprite sprite;
    public bool newCharacterTalking;
    public bool init;

    public DialogueArgs(string name, string message, Sprite sprite, bool newCharacterTalking, bool init = false)
    {
        this.name = name;
        this.message = message;
        this.sprite = sprite;
        this.newCharacterTalking = newCharacterTalking;
        this.init = init;
    }
}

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
    bool gamePaused = false;

    [Header("Screen Effects:")]
    public Image blackFadeImage;
    public TMP_Text doubleJumpText;

    [Header("Intro:")]
    public Image introLogoImage;
    public TMP_Text introText;

    [Header("Outro:")]
    public Image outroBG;
    public Image outroTransform;
    public Image outroLogo;
    public TMP_Text outroText;

    [Header("Boss UI:")]
    public Image bossBarParent;
    public Slider redBossBar;
    public Image redBossBarBG;
    public Image redBossBarFill;
    public Slider blueBossBar;
    public Image blueBossBarBG;
    public Image blueBossBarFill;
    public TMP_Text bossName;
    public Image bossGreenDeco;
    public TMP_Text bossIntroName;

    [Header("Quest UI:")]
    public TMP_Text interactPopup;
    public TMP_Text questObjectiveTitle;
    public TMP_Text questObjectiveText;
    public Image questObjectiveKnob;
    public Image questObjectiveLine;

    [Header("Debug:")]
    public Button playTrack1Test;
    public Button playTrack2Test;
    public Button playSFXTest;

    [Header("Dialogue:")]
    public Image dialogueBoxBG;
    public TMP_Text dialogueText;
    public TMP_Text alvarNameText;
    public TMP_Text npcNameText;
    public Image alvarImage;
    public Image npcImage;
    public Image alvarNameBG;
    public Image npcNameBG;

    [HideInInspector] public SoundEffect currentDialogueSFX = null;

    [Header("Healing:")]
    public Image healAxeImage;
    public Image healAxeGlowImage;
    public Sprite healAxe0;
    public Sprite healAxe1;
    public Sprite healAxe2;
    public Sprite healAxe3;
    public Image healSymbol;
    public Image hpSymbol;
    public Image hpBarBG;

    public bool typingDialogue = false;
    public bool canSkipDialogue = false;
    public bool skipDialogue = false;

    private const float dialogueAnimationTime = 0.25f;
    private float dialogueSkipTypingTimer;

    public Coroutine dialogueRoutine;
    public DialogueArgs dialogueArgs;
    private string currentDialogueTweenId = null;

    [Header("Onboarding:")]
    public Image onboardingPopupBG;
    public TMP_Text onboardingText;
    public TMP_Text onboardingKeyText;
    public Image onboardingKey;
    public Image onboardingScreenCover;

    [Header("Choies:")]
    public Image choiceBoxBG;
    public Button choice1Button;
    public Button choice2Button;
    public Button choice3Button;
    public Button exitChoiceButton;

    public int selectedChoice = -1;

    void Awake()
    {
        g = Global.Instance;
    }

    private void Start()
    {
        playTrack1Test.onClick.AddListener(PlayTrack1Test);
        playTrack2Test.onClick.AddListener(PlayTrack2Test);
        playSFXTest.onClick.AddListener(PlaySFXTest);

        choice1Button.onClick.AddListener(() => { SelectChoice(0); });
        choice2Button.onClick.AddListener(() => { SelectChoice(1); });
        choice3Button.onClick.AddListener(() => { SelectChoice(2); });
        exitChoiceButton.onClick.AddListener(() => { SelectChoice(-1); });
    }

    private void Update()
    {
        if (g.input.esc.GetDown())
        {
            if (!g.inMainMenu)
                TogglePauseMenu(!gamePaused);
        }

        Time.timeScale = gamePaused ? 0f : 1f;


        if (typingDialogue && dialogueSkipTypingTimer > 0)
        {
            dialogueSkipTypingTimer -= Time.deltaTime;
        }

        if (dialogueArgs != null)
        {
            if (dialogueArgs.name != "")
            {
                if ((g.input.jump.GetDown() || g.input.attack.GetDown()) && typingDialogue && dialogueSkipTypingTimer <= 0f && !canSkipDialogue)
                {
                    StopCoroutine(dialogueRoutine);
                    SkipDialogueAnimation();
                }
                else if ((g.input.jump.GetDown() || g.input.attack.GetDown()) && canSkipDialogue)
                {
                    skipDialogue = true;
                }
            }
        }

        healAxeGlowImage.gameObject.SetActive(g.player_stateManager.healBar >= 100);

        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            healAxeImage.gameObject.SetActive(false);
            healAxeGlowImage.gameObject.SetActive(false);
            healSymbol.gameObject.SetActive(false);
            hpSymbol.gameObject.SetActive(false);
        }
        else
        {
            healAxeImage.gameObject.SetActive(true);
            healAxeGlowImage.gameObject.SetActive(false);
            healSymbol.gameObject.SetActive(false);
            hpSymbol.gameObject.SetActive(true);

            if (g.player_stateManager.healBar >= 100)
            {
                healAxeGlowImage.gameObject.SetActive(true);
                healSymbol.gameObject.SetActive(true);
                healAxeImage.sprite = healAxe3;
            }
            else if (g.player_stateManager.healBar > 66)
            {
                healAxeImage.sprite = healAxe2;
            }
            else if (g.player_stateManager.healBar > 33)
            {
                healAxeImage.sprite = healAxe1;
            }
            else
            {
                healAxeImage.sprite = healAxe0;
            }
        }
    }

    private void SelectChoice(int choice)
    {
        DOTween.Kill("ChoiceFadeRoutine");

        selectedChoice = choice;

        choice1Button.interactable = false;
        choice2Button.interactable = false;
        choice3Button.interactable = false;
        exitChoiceButton.interactable = false;

        choiceBoxBG.DOFade(0f, 0.5f).SetId("ChoiceFadeRoutine").OnComplete(() => {
            skipDialogue = true;

            choice1Button.gameObject.SetActive(false);
            choice2Button.gameObject.SetActive(false);
            choice3Button.gameObject.SetActive(false);
            exitChoiceButton.gameObject.SetActive(false);
        });
        choice1Button.image.DOFade(0f, 0.5f).SetId("ChoiceFadeRoutine");
        choice2Button.image.DOFade(0f, 0.5f).SetId("ChoiceFadeRoutine");
        choice3Button.image.DOFade(0f, 0.5f).SetId("ChoiceFadeRoutine");
        exitChoiceButton.image.DOFade(0f, 0.5f).SetId("ChoiceFadeRoutine");
        choice1Button.GetComponentInChildren<TMP_Text>().DOFade(0f, 0.5f).SetId("ChoiceFadeRoutine");
        choice2Button.GetComponentInChildren<TMP_Text>().DOFade(0f, 0.5f).SetId("ChoiceFadeRoutine");
        choice3Button.GetComponentInChildren<TMP_Text>().DOFade(0f, 0.5f).SetId("ChoiceFadeRoutine");
        exitChoiceButton.GetComponentInChildren<TMP_Text>().DOFade(0f, 0.5f).SetId("ChoiceFadeRoutine");
    }

    public void InitChoices(string choice1, string choice2 = "", string choice3 = "")
    {
        DOTween.Kill("ChoiceFadeRoutine");

        choice1Button.GetComponentInChildren<TMP_Text>().text = choice1;
        choice2Button.GetComponentInChildren<TMP_Text>().text = choice2;
        choice3Button.GetComponentInChildren<TMP_Text>().text = choice3;

        choice1Button.gameObject.SetActive(true);
        choice2Button.gameObject.SetActive(true);
        choice3Button.gameObject.SetActive(true);
        exitChoiceButton.gameObject.SetActive(true);

        choice1Button.interactable = true;
        choice2Button.interactable = true;
        choice3Button.interactable = true;
        exitChoiceButton.interactable = true;

        choiceBoxBG.DOFade(1f, 0.5f).SetId("ChoiceFadeRoutine");

        choice1Button.image.DOFade(1f, 0.5f).SetId("ChoiceFadeRoutine");

        if (choice2 != "")
            choice2Button.image.DOFade(1f, 0.5f).SetId("ChoiceFadeRoutine");
        if (choice3 != "")
            choice3Button.image.DOFade(1f, 0.5f).SetId("ChoiceFadeRoutine");

        exitChoiceButton.image.DOFade(1f, 0.5f).SetId("ChoiceFadeRoutine");

        choice1Button.GetComponentInChildren<TMP_Text>().DOFade(1f, 0.5f).SetId("ChoiceFadeRoutine");

        if (choice2 != "")
            choice2Button.GetComponentInChildren<TMP_Text>().DOFade(1f, 0.5f).SetId("ChoiceFadeRoutine");
        if (choice3 != "")
            choice3Button.GetComponentInChildren<TMP_Text>().DOFade(1f, 0.5f).SetId("ChoiceFadeRoutine");

        exitChoiceButton.GetComponentInChildren<TMP_Text>().DOFade(1f, 0.5f).SetId("ChoiceFadeRoutine");
    }

    public void StartStartGameRoutine()
    {
        StartCoroutine(StartGame());
    }

    public IEnumerator StartGame()
    {
        g.restartingScene = true;

        blackFadeImage.DOFade(1f, 0.5f);

        yield return new WaitForSeconds(0.55f);

        if (!g.hasSeenGameIntro)
        {
            yield return new WaitForSeconds(3f);

            introLogoImage.DOFade(1f, 6f);

            yield return new WaitForSeconds(6f);

            introText.DOFade(1f, 6f);

            yield return new WaitForSeconds(8f);

            introLogoImage.DOFade(0f, 4f).OnComplete(() => { introLogoImage.gameObject.SetActive(false); });

            yield return new WaitForSeconds(6f);

            introText.DOFade(0f, 4f).OnComplete(() => { introText.gameObject.SetActive(false); });
            g.sound_manager.StopMusic(4f);

            yield return new WaitForSeconds(4f);

            g.sound_manager.PlaySFX(SFX.FallOffWall, false, 0.75f, 1f);

            yield return new WaitForSeconds(0.5f);

            g.hasSeenGameIntro = true;
            g.player_stateManager.currentHealth = 25;
        }

        SceneManager.LoadScene("OnboardingScene");

        yield return new WaitForSeconds(1f);

        blackFadeImage.DOFade(0f, 0.5f);
        g.sound_manager.PlayMusic(Music.ExplorationMusic, 1f, true);
    }

    public void QuestPopupAppear(string objective)
    {
        questObjectiveTitle.DOFade(1f, 0.5f);
        questObjectiveKnob.DOFade(1f, 0.5f);
        questObjectiveLine.DOFade(1f, 0.5f);

        questObjectiveText.text = objective;
        questObjectiveText.DOFade(1f, 0.5f);
    }

    public void QuestPopupDisappear()
    {
        questObjectiveTitle.DOFade(0f, 0.5f);
        questObjectiveKnob.DOFade(0f, 0.5f);
        questObjectiveLine.DOFade(0f, 0.5f);
        questObjectiveText.DOFade(0f, 0.5f);
    }

    public IEnumerator DialogueBox(string name, string message, Sprite sprite, SFX sfx, bool newCharacterTalking, int cps, bool init = false, bool close = false, bool reset = false)
    {
        if (reset)
        {
            DOTween.Kill("DialogueCloseAnimation");
            DOTween.Kill("DialogueAnimation");

            alvarImage.color = new Color(1, 1, 1, 0);
            npcImage.color = new Color(1, 1, 1, 0);
            alvarNameText.color = new Color(0, 0, 0, 0);
            npcNameText.color = new Color(0, 0, 0, 0);
            dialogueBoxBG.color = new Color(1, 1, 1, 0);
            alvarNameBG.color = new Color(1, 1, 1, 0);
            npcNameBG.color = new Color(1, 1, 1, 0);

            alvarImage.transform.DOScale(0.85f, 0).SetUpdate(true);
            npcImage.transform.DOScale(0.85f, 0).SetUpdate(true);

            dialogueText.text = "";

            skipDialogue = false;

            yield break;
        }

        float animationTime = dialogueAnimationTime;

        dialogueArgs = new DialogueArgs(name, message, sprite, newCharacterTalking, init);

        typingDialogue = true; canSkipDialogue = false;
        dialogueSkipTypingTimer = dialogueAnimationTime;

        bool isAlvar = name == "ALVAR";
        bool isPopup = name == "POPUP";

        dialogueText.text = "";

        if (sfx != SFX.TestSFX)
        {
            if (currentDialogueSFX != null && currentDialogueSFX.audioSource != null)
                currentDialogueSFX.audioSource.Stop();

            currentDialogueSFX = g.sound_manager.PlaySFX(sfx, false, 0.75f, 1f);
        }

        if (init)
        {
            dialogueBoxBG.DOFade(1f, animationTime).SetUpdate(true);
            dialogueBoxBG.gameObject.SetActive(true);
        }
        else if (close)
        {
            alvarImage.DOFade(0f, animationTime).SetUpdate(true).SetId("DialogueCloseAnimation");
            alvarImage.transform.DOScale(0.85f, animationTime).SetUpdate(true).SetId("DialogueCloseAnimation");

            npcImage.DOFade(0f, animationTime).SetUpdate(true).SetId("DialogueCloseAnimation");
            npcImage.transform.DOScale(0.85f, animationTime).SetUpdate(true).SetId("DialogueCloseAnimation");

            alvarNameText.DOFade(0f, animationTime).SetUpdate(true).SetId("DialogueCloseAnimation");
            npcNameText.DOFade(0f, animationTime).SetUpdate(true).SetId("DialogueCloseAnimation");

            alvarNameBG.DOFade(0f, animationTime).SetUpdate(true).SetId("DialogueCloseAnimation");
            npcNameBG.DOFade(0f, animationTime).SetUpdate(true).SetId("DialogueCloseAnimation");

            dialogueBoxBG.DOFade(0f, animationTime).SetUpdate(true).OnComplete(() =>
            {
                dialogueBoxBG.gameObject.SetActive(false);
            }).SetId("DialogueCloseAnimation");

            yield break;
        }

        dialogueText.alignment = isPopup ? TextAlignmentOptions.Center : TextAlignmentOptions.TopLeft;

        if (!isPopup)
        {
            dialogueBoxBG.rectTransform.sizeDelta = new Vector2(dialogueBoxBG.rectTransform.sizeDelta.x, 230f);
            dialogueBoxBG.rectTransform.anchoredPosition = new Vector2(dialogueBoxBG.rectTransform.anchoredPosition.x, -190f);

            if (isAlvar)
            {
                //alvarImage.sprite = sprite;

                if (!init && newCharacterTalking)
                {
                    npcImage.DOFade(0.5f, animationTime).SetUpdate(true);
                    npcImage.transform.DOScale(0.85f, animationTime).SetUpdate(true);

                    alvarImage.DOFade(1f, animationTime).SetUpdate(true);
                    alvarImage.transform.DOScale(1f, animationTime).SetUpdate(true);

                    npcNameText.DOFade(0.5f, animationTime).SetUpdate(true);
                    alvarNameText.DOFade(1f, animationTime).SetUpdate(true);

                    alvarNameBG.DOFade(1f, animationTime).SetUpdate(true);
                    npcNameBG.DOFade(0.5f, animationTime).SetUpdate(true);
                }
                else if (init)
                {
                    alvarImage.DOFade(1f, animationTime).SetUpdate(true);
                    alvarImage.transform.DOScale(1f, animationTime).SetUpdate(true);

                    alvarNameText.DOFade(1f, animationTime).SetUpdate(true);
                    alvarNameBG.DOFade(1f, animationTime).SetUpdate(true);
                }
            }
            else
            {
                //npcImage.sprite = sprite;

                if (!isPopup)
                    npcNameText.text = name;

                if (!init && newCharacterTalking)
                {
                    npcImage.DOFade(1f, animationTime).SetUpdate(true);
                    npcImage.transform.DOScale(1f, animationTime).SetUpdate(true);

                    alvarImage.DOFade(0.5f, animationTime).SetUpdate(true);
                    alvarImage.transform.DOScale(0.85f, animationTime).SetUpdate(true);

                    npcNameText.DOFade(1f, animationTime).SetUpdate(true);
                    alvarNameText.DOFade(0.5f, animationTime).SetUpdate(true);

                    npcNameBG.DOFade(1f, animationTime).SetUpdate(true);
                    alvarNameBG.DOFade(0.5f, animationTime).SetUpdate(true);
                }
                else if (init)
                {
                    npcImage.DOFade(1f, animationTime).SetUpdate(true);
                    npcImage.transform.DOScale(1f, animationTime).SetUpdate(true);

                    npcNameText.DOFade(1f, animationTime).SetUpdate(true);
                    npcNameBG.DOFade(1f, animationTime).SetUpdate(true);
                }
            }
        }
        else
        {
            dialogueBoxBG.rectTransform.sizeDelta = new Vector2(dialogueBoxBG.rectTransform.sizeDelta.x, 76.66666f);
        }

        List<int> cpsForEachCharacter = new List<int>();
        List<float> waitTimesForEachCharacter = new List<float>();

        string newMessage = "";

        bool inHTML = false;
        string htmlType = "";
        string htmlVar = "";
        bool reachedHTMLVar = false;

        int currentCPS = cps;
        float pendingWait = 0f;

        for (int i = 0; i < message.Length; i++)
        {
            char c = message[i];

            if (inHTML)
            {
                if (c == '=')
                {
                    reachedHTMLVar = true;
                }
                else if (c == '>')
                {
                    inHTML = false;
                    reachedHTMLVar = false;

                    if (htmlType == "cps")
                    {
                        currentCPS = int.Parse(htmlVar);
                    }
                    else if (htmlType == "wait")
                    {
                        pendingWait = float.Parse(htmlVar, CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        newMessage += $"<{htmlType}={htmlVar}>";
                    }

                    htmlType = "";
                    htmlVar = "";
                }
                else
                {
                    if (reachedHTMLVar)
                        htmlVar += c;
                    else
                        htmlType += c;
                }

                continue;
            }

            if (c == '<')
            {
                inHTML = true;
                continue;
            }

            cpsForEachCharacter.Add(currentCPS);
            waitTimesForEachCharacter.Add(pendingWait);
            pendingWait = 0f;

            newMessage += c;
        }

        message = newMessage;

        dialogueText.text = message;
        dialogueText.ForceMeshUpdate();

        TMP_TextInfo textInfo = dialogueText.textInfo;

        Color32[] newVertexColors;
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];
            if (!charInfo.isVisible) continue;

            int vertexIndex = charInfo.vertexIndex;
            newVertexColors = textInfo.meshInfo[charInfo.materialReferenceIndex].colors32;

            for (int j = 0; j < 4; j++)
                newVertexColors[vertexIndex + j].a = 0;
        }

        dialogueText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            float characterDelay = 1f / cpsForEachCharacter[i];
            float waitTime = waitTimesForEachCharacter[i];

            yield return new WaitForSecondsRealtime(waitTime);

            TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

            if (!charInfo.isVisible) continue;

            int materialIndex = charInfo.materialReferenceIndex;
            int vertexIndex = charInfo.vertexIndex;
            newVertexColors = textInfo.meshInfo[materialIndex].colors32;

            DOTween.ToAlpha(() => newVertexColors[vertexIndex], x =>
            {
                for (int j = 0; j < 4; j++)
                    newVertexColors[vertexIndex + j] = x;
                dialogueText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
            }, 1f, characterDelay * 0.8f).SetId("DialogueAnimation").SetUpdate(true);

            yield return new WaitForSecondsRealtime(characterDelay);
        }

        typingDialogue = false;
        canSkipDialogue = true;
    }

    private void SkipDialogueAnimation()
    {
        DOTween.Kill("DialogueAnimation", true);

        if (currentDialogueSFX != null && currentDialogueSFX.audioSource != null)
            currentDialogueSFX.audioSource.Stop();

        dialogueText.ForceMeshUpdate();
        var textInfo = dialogueText.textInfo;

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            var ci = textInfo.characterInfo[i];
            if (!ci.isVisible) continue;

            var colors = textInfo.meshInfo[ci.materialReferenceIndex].colors32;
            int vIndex = ci.vertexIndex;
            for (int j = 0; j < 4; j++)
                colors[vIndex + j].a = 255;
        }

        dialogueText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);

        typingDialogue = false;
        canSkipDialogue = true;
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

        redBossBar.value = 0f;

        DOTween.To(() => redBossBar.value, x => redBossBar.value = x, 1f, fadeDuration);

        redBossBarBG.DOFade(1f, fadeDuration);
        redBossBarFill.DOFade(1f, fadeDuration);

        bossName.DOFade(1f, fadeDuration);
        bossGreenDeco.DOFade(1f, fadeDuration);
    }

    public void FadeOutBossBar()
    {
        float fadeDuration = 1f;
        redBossBarBG.DOFade(0f, fadeDuration);
        redBossBarFill.DOFade(0f, fadeDuration);
        blueBossBarBG.DOFade(0f, fadeDuration);
        blueBossBarFill.DOFade(0f, fadeDuration);

        bossName.DOFade(0f, fadeDuration);
        bossGreenDeco.DOFade(0f, fadeDuration);
    }

    public void FadeInBossName()
    {
        bossIntroName.DOFade(1f, 1f).OnComplete(() =>
        {
            bossIntroName.DOFade(0f, 1f).SetDelay(3f);
        });
    }

    public void ToggleHud(bool toggleValue)
    {
        _HUD.SetActive(toggleValue);
    }
    public void TogglePauseMenu(bool pauseState)
    {
        gamePaused = !gamePaused;
        _pauseRoot.SetActive(pauseState);
        _HUD.SetActive(!pauseState);

        if (gamePaused)
        {
            g.sound_manager.PauseAllSFX(true);
            g.sound_manager.PauseMusic(true);
            g.player_stateManager.inputHandler.inputDisabled = true;
        }
        else
        {
            g.sound_manager.PauseAllSFX(false);
            g.sound_manager.PauseMusic(false);
            g.player_stateManager.inputHandler.inputDisabled = false;
        }

    }

    public void QuiteToMainMenu()
    {
        FadeOutBossBar();
        TogglePauseMenu(false);
        ToggleHud(false);
        gamePaused = false;
        Time.timeScale = 1f;
        g.player_inputHandler.inputDisabled = false;
        //g.sound_manager.StopAllSFXs();
        //g.sound_manager.StopMusic();
        g.player_stateManager.Reset();
        g.respawn_manager.ResetCheckpoints();

        g.save_data.UpdateListedRoomPersistentObjects();

        SceneManager.LoadScene("MainMenu");
    }

    public void OpenPanel(GameObject paneltToOpen)
    {

        _pauseRoot.SetActive(false);    //disable the main pause menu 
        paneltToOpen.SetActive(true);   //enable the menu you're trying to open
    }

    public void ClosePanel(GameObject panelToClose)
    {
        _pauseRoot.SetActive(true);
        panelToClose.SetActive(false);
    }


}
