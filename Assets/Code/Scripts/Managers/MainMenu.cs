using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    Global g;

    [SerializeField] private Canvas _mainMenuCanvas;

    private void Start()
    {
        g = Global.Instance;
    }

    public void StartGame()
    {
        SceneManager.LoadScene(2);  //Initialize is 0, MainMenu is 1 and so the first playable level should be 2
    }

    public void OpenSettings()
    {
        g.ui_manager.TogglePauseMenu(true);
        _mainMenuCanvas.gameObject.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
