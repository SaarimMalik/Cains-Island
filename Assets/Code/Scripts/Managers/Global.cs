using UnityEngine;
using UnityEngine.SceneManagement;

public class Global : MonoBehaviour
{
    private static Global instance;
    public static Global Instance
    {
        get
        {
            if (instance == null)
                instance = GameObject.FindGameObjectWithTag("Global").GetComponent<Global>();

            return instance;
        }
    }

    [Header("Scripts:")]
    public PlayerMovement player_movement;
    public CameraManager camera_manager;
    public RoomLoader room_loader;
    public UIManager ui_manager;
    public SoundManager sound_manager;

    [Header("Objects:")]
    public Camera cam;
    public GameObject player;

    //[Header("Variables:")]
    // none yet but should be used for generic variables that dont fit in other scripts linked here

    void Awake()
    {
        instance = this;

        DontDestroyOnLoad(gameObject);
        DontDestroyOnLoad(player);
        DontDestroyOnLoad(cam.gameObject);
        DontDestroyOnLoad(ui_manager.playerUICanvas);
        DontDestroyOnLoad(ui_manager.eventSystem);

        SceneManager.sceneLoaded += OnSceneLoad;

        SceneManager.LoadScene(Init.startSceneName);
    }

    private void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        sound_manager.StopAllSFXs();

        GameObject[] mainCameras = GameObject.FindGameObjectsWithTag("MainCamera");

        foreach (GameObject cam in mainCameras)
        {
            if (!IsDontDestroyOnLoad(cam))
                Destroy(cam);
        }
    }

    public bool IsDontDestroyOnLoad(GameObject obj)
    {
        return obj.scene.name == "DontDestroyOnLoad";
    }
}
