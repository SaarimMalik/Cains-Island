#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;


public class LoadZone : MonoBehaviour
{
#if UNITY_EDITOR
    public SceneAsset roomToLoad;
#endif
    public int newRoomSpawnPointIndex;

    public RoomExitDirection exitDirection;
}
