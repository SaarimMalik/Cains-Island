using NUnit.Framework;
using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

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

    public CombatTracker combat_tracker;
    public Math math;
    public HitboxManager hitbox_manager;
    public ParticleManager particle_manager;
    public SaveData save_data;
    public Pathfinding path_finding;
    public CInput input;
    public CinemachineImpulseSource camShaker;
    public RespawnManager respawn_manager;

    public Room current_room;

    [HideInInspector] public PlayerStateManager player_stateManager;
    [HideInInspector] public InputHandler player_inputHandler;


    [Header("Objects:")]
    public Camera cam;
    public GameObject followCam;
    public GameObject townCam;
    public GameObject player;
    public GameObject aimIKTarget;

    [Header("Variables:")]
    public LayerMask groundLayer;
    public LayerMask foregroundLayer;
    public static bool initialized = false;
    public bool immortal;

    public bool restartingScene = false;
    public bool inMainMenu = false;
    public Vector3 respawnPos = Vector3.zero;
    public string respawnScene;

    public string witchName = "???";

    public bool hasDoneGrappleTutorial = false;
    public bool hasSeenBossIntro = false;
    public bool hasSeenGameIntro = false;
    public bool hasSeenHealTutorial = false;

    void Awake()
    {
        instance = this;

        DontDestroyOnLoad(gameObject);
        DontDestroyOnLoad(player);
        DontDestroyOnLoad(aimIKTarget);
        DontDestroyOnLoad(cam.gameObject);
        DontDestroyOnLoad(followCam);
        DontDestroyOnLoad(townCam);
        DontDestroyOnLoad(ui_manager.playerUICanvas);
        DontDestroyOnLoad(ui_manager.eventSystem);

        player_stateManager = player.GetComponent<PlayerStateManager>();
        player_inputHandler = player.GetComponent<InputHandler>();


        SceneManager.sceneLoaded += OnSceneLoad;

        initialized = true;
        SceneManager.LoadScene(Init.startSceneName);
    }

    private void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        sound_manager.StopAllSFXs();

        GameObject[] mainCameras = GameObject.FindGameObjectsWithTag("MainCamera");

        inMainMenu = SceneManager.GetActiveScene().name == "MainMenu";

        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            cam.gameObject.SetActive(false);
            ui_manager.ToggleHud(false);
            ui_manager.eventSystem.gameObject.SetActive(false);
            restartingScene = true;
            player_stateManager.PlayerInMenu();
            sound_manager.PlayMusic(Music.MenuMusic, 1f, true);
        }
        else if(SceneManager.GetActiveScene().name =="TownScene")
        {
            cam.gameObject.SetActive(false);
            cam.gameObject.SetActive(true);

            respawn_manager.ClearCheckPoints();
            townCam.gameObject.SetActive(true);
            followCam.SetActive(false);
            player_stateManager.PlayerInTown();
        }
        else 
        {
            foreach (GameObject cam in mainCameras)
            {
                if (!IsDontDestroyOnLoad(cam))
                    Destroy(cam);
            }
            cam.gameObject.SetActive(true);

            respawn_manager.ClearCheckPoints();
            respawn_manager.ResetCheckpoints();

            townCam.gameObject.SetActive(false);
            followCam.SetActive(true);
            ui_manager.ToggleHud(true);
            ui_manager.eventSystem.gameObject.SetActive(true);

            player_stateManager.PlayerOutOfTown();
        }


        GameObject roomObj = GameObject.FindGameObjectWithTag("Room");

        if (Init.trueIfFirstInit || restartingScene)
        {
            if (roomObj == null)
                return;

            Room room = roomObj.GetComponent<Room>();

            if (room.debugSpawnPosition != null)
            {
                if(respawnPos != Vector3.zero && respawnScene == SceneManager.GetActiveScene().name)
                {
                    player_stateManager.rb.position = respawnPos;
                    player_stateManager.rb.linearVelocity = Vector3.zero;
                    restartingScene = false;
                }
                else
                {
                    player_stateManager.rb.position = room.debugSpawnPosition.position;
                    player_stateManager.rb.linearVelocity = Vector3.zero;
                    restartingScene = false;
                }
            }

            Init.trueIfFirstInit = false;
        }

        if (roomObj == null)
            return;

        current_room = roomObj.GetComponent<Room>();

        

        save_data.InitializeRoomPersistentObjectReferences();
        save_data.UpdateRoomPersistentObjectsToListedState();
    }

    public bool IsDontDestroyOnLoad(GameObject obj)
    {
        return obj.scene.name == "DontDestroyOnLoad";
    }

    public bool ArrayContainsObject(Array array, object obj)
    {
        foreach (object o in array)
        {
            if (Equals(obj, o))
                return true;
        }

        return false;
    }

    public T GetEnumFromString<T>(string value) where T : struct
    {
        if (Enum.TryParse(value, true, out T result))
        {
            return result;
        }

        throw new ArgumentException("Enum value does not exist.");
    }

    public T GetEnumFromIndex<T>(int index) where T : struct
    {
        T[] values = (T[])Enum.GetValues(typeof(T));

        return values[index];
    }

    public void ResetCurrentScene()
    {
        save_data.UpdateListedRoomPersistentObjects();

        ui_manager.FadeOutBossBar();
        combat_tracker.Reset();
        player_stateManager.Reset();
        restartingScene = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
