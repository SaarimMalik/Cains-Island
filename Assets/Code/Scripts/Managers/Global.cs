using System.Net;
using Unity.VisualScripting;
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
    public CameraManager camera_manager;
    public RoomLoader room_loader;
    public UIManager ui_manager;
    public SoundManager sound_manager;
    public GameManager game_manager;

    public Room current_room;

    [HideInInspector] public PlayerShoot player_shoot;
    [HideInInspector] public PlayerMovement player_movement;
    [HideInInspector] public PlayerStats player_stats;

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

        player_shoot = player.GetComponent<PlayerShoot>();
        player_movement = player.GetComponent<PlayerMovement>();
        player_stats = player.GetComponent<PlayerStats>();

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

        GameObject roomObj = GameObject.FindGameObjectWithTag("Room");

        if (Init.trueIfFirstInit)
        {
            if (roomObj == null)
                return;

            Room room = roomObj.GetComponent<Room>();

            if (room.debugSpawnPosition != null)
            {
                player_movement.rb3D.position = room.debugSpawnPosition.position;
                player_movement.rb3D.linearVelocity = Vector3.zero;
            }

            Init.trueIfFirstInit = false;
        }

        if (roomObj == null)
            return;

        current_room = roomObj.GetComponent<Room>();
    }

    public bool IsDontDestroyOnLoad(GameObject obj)
    {
        return obj.scene.name == "DontDestroyOnLoad";
    }

    
}
