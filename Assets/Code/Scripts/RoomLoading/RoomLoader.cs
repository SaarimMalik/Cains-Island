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

    public SceneAsset[] rooms;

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

        g.player_movement.enabled = false;
        //g.player_movement.rb2D.bodyType = RigidbodyType2D.Static;

        float moveDistance = 3f;

        Vector2 moveOffset = Vector2.zero;
        switch (exitDirection)
        {
            case RoomExitDirection.Left:
                moveOffset = new Vector2(-moveDistance, 0f);
                break;
            case RoomExitDirection.Right:
                moveOffset = new Vector2(moveDistance, 0f);
                break;
            case RoomExitDirection.Up:
                moveOffset = new Vector2(0f, moveDistance);
                break;
            case RoomExitDirection.Down:
                moveOffset = new Vector2(0f, -moveDistance);
                break;
        }

        g.player.transform.DOMove((Vector2)g.player.transform.position + moveOffset, 1f);

        g.ui_manager.blackFadeImage.DOFade(1f, 0.5f).SetEase(Ease.Linear);

        yield return new WaitForSeconds(0.55f);

        g.player.transform.DOKill();

        Room newRoom;

        SceneManager.LoadScene(roomName);
        yield return null;

        newRoom = GameObject.FindGameObjectWithTag("Room").GetComponent<Room>();

        g.player_movement.transform.position = newRoom.loadZones[spawnPointIndex].transform.position;
        g.player.transform.DOMove((Vector2)g.player.transform.position + moveOffset, 1f).SetEase(Ease.OutCubic);

        g.ui_manager.blackFadeImage.DOFade(0f, 0.5f).SetEase(Ease.Linear);

        g.cam.transform.position = g.player.transform.position + new Vector3(0, 0, -20);

        yield return new WaitForSeconds(0.55f);

        g.player.transform.DOKill();

        g.player_movement.enabled = true;
        //g.player_movement.rb2D.bodyType = RigidbodyType2D.Dynamic;

        isLoadingRoom = false;
    }
}
