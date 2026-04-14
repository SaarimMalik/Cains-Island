using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomBoundsAssigner : MonoBehaviour
{
    Global g;

    private CinemachineConfiner3D roomBinder;
    [SerializeField] private Collider roomBounds;

    private void Start()
    {
        g = Global.Instance;

        roomBinder = g.followCam.GetComponent<CinemachineConfiner3D>();

        roomBinder.BoundingVolume = roomBounds;
    }

    private void OnEnable()
    {
        
    }
}
