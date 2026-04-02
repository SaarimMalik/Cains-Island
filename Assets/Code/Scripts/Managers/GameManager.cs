using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    Global g;

    [SerializeField] private bool _isGamePaused = false;
    private Vector3 _playerStartPos;

    public float hitStun = 0;
    public float timeScale = 1f;

    public int enemyIDCounter = 0;

    void Awake()
    {
        g = Global.Instance;

    }

    private void Start()
    {
        _playerStartPos = g.player.transform.position;
    }


    void Update()
    {
        if(Input.GetKeyDown("escape"))
        {
            TogglePauseGame();
        }

        if (hitStun > 0)
        {
            hitStun -= Time.unscaledDeltaTime;
            Time.timeScale = 0;
        }
        else
        {
            Time.timeScale = timeScale;
        }
    }

    public void TogglePauseGame()
    {
        _isGamePaused = !_isGamePaused;
        Time.timeScale = _isGamePaused ? 0f :1f;    
        g.player_movement.enabled = !_isGamePaused;
        g.player_shoot.enabled = !_isGamePaused;
        g.sound_manager.PauseAllSFX(_isGamePaused);
        g.sound_manager.PauseMusic(_isGamePaused);
        g.ui_manager.TogglePauseMenu(_isGamePaused);
    }

    public void RestartLevel()
    {
        
        TogglePauseGame();
        g.player_movement.ResetAll();
        g.player_shoot.ResetAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ResetPlayer()
    {
       g.player.transform.position = _playerStartPos;
    }
}
