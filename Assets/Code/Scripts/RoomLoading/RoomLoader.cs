using DG.Tweening;
using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum RoomExitDirection
{
    Up, Down, Left, Right
}

public class RoomLoader : MonoBehaviour
{
    Global g;

    [HideInInspector] public bool isLoadingRoom = false;

    void Awake()
    {
        g = Global.Instance;
    }

    void Update()
    {

    }

    public IEnumerator LoadRoom(string roomName, int spawnPointIndex, RoomExitDirection exitDirection)
    {
        if (isLoadingRoom)
            yield break;

        isLoadingRoom = true;

        g.player_stateManager.FreezePlayer();

        float moveForce = 100f;

        Vector2 moveDirection = Vector2.zero;
        switch (exitDirection)
        {
            case RoomExitDirection.Left:
                moveDirection = new Vector2(-moveForce, 0f);
                break;
            case RoomExitDirection.Right:
                moveDirection = new Vector2(moveForce, 0f);
                break;
            case RoomExitDirection.Up:
                moveDirection = new Vector2(0f, moveForce);
                break;
            case RoomExitDirection.Down:
                moveDirection = new Vector2(0f, -moveForce);
                break;
        }

        g.player_stateManager.rb.AddForce(moveDirection);

        g.ui_manager.blackFadeImage.DOFade(1f, 0.5f).SetEase(Ease.Linear);

        yield return new WaitForSeconds(0.55f);

        g.save_data.UpdateListedRoomPersistentObjects();

        Room newRoom;

        SceneManager.LoadScene(roomName);
        yield return null;

        newRoom = GameObject.FindGameObjectWithTag("Room").GetComponent<Room>();

        g.current_room = newRoom;

        g.save_data.InitializeRoomPersistentObjectReferences();
        g.save_data.UpdateRoomPersistentObjectsToListedState();

        g.sound_manager.PlayMusic(newRoom.roomAudio, 1f, true);

        g.player_stateManager.transform.position = newRoom.loadZones[spawnPointIndex].transform.position;

        RaycastHit groundSearch;
        if (Physics.Raycast(g.player.transform.position, Vector3.down, out groundSearch, 5f, LayerMask.GetMask("Ground")))
        {
            g.player_stateManager.transform.position = groundSearch.point + (Vector3.up * g.player_stateManager.playerCollider.bounds.extents.y) + new Vector3(0, 0.05f);
        }

        g.player_stateManager.rb.linearVelocity = Vector3.zero;
        g.player_stateManager.rb.AddForce(moveDirection * 4f);

        g.ui_manager.blackFadeImage.DOFade(0f, 0.3f).SetEase(Ease.Linear);

        g.cam.transform.position = g.player.transform.position + new Vector3(0, 0, -20);

        yield return new WaitForSeconds(0.35f);

        g.player_stateManager.UnfreezePlayer();

        isLoadingRoom = false;
    }
}
