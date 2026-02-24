using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class GameManager : MonoBehaviour
{
    Global g;

    [SerializeField] private bool _isGamePaused = false;

    void Awake()
    {
        g = Global.Instance;
    }


    void Update()
    {
        if(Input.GetKeyDown("escape"))
        {
            TogglePauseGame();
            Debug.Log("Paused game");
        }

        
    }

    public void TogglePauseGame()
    {
        _isGamePaused = !_isGamePaused;
        Time.timeScale = _isGamePaused ? 0f :1f;    
        g.player_movement.enabled = !_isGamePaused;
        g.player_shoot.enabled = !_isGamePaused;
        g.sound_manager.StopAllSFXs();
        g.ui_manager.TogglePauseMenu(_isGamePaused);
    }
}
