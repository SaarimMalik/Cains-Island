using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    Global g;

    [SerializeField] private Canvas _mainMenuCanvas;
    [SerializeField] private GameObject thingsToDisable;
    [SerializeField] private GameObject settingsMenu;

    private void Start()
    {
        g = Global.Instance;

        g.sound_manager.PlayMusic(Music.MenuMusic, 1f, true);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("OnboardingScene 1");  //Initialize is 0, MainMenu is 1 and so the first playable level should be 2

        g.sound_manager.StopMusic();
    }

    public void OpenSettings(bool toggle)
    {
        thingsToDisable.SetActive(!toggle);
        settingsMenu.SetActive(toggle);   
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
