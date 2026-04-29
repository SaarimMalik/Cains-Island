using Unity.Cinemachine;
using UnityEngine;

public class CameraZone : MonoBehaviour
{
    Global g;

    [SerializeField] private CinemachineCamera cineCam;
    [SerializeField] private Vector3 boxSize;
    [SerializeField] private bool staticCam;
    [SerializeField] private bool resetOnExit;

    [Header("FollowCam Settings:")]
    [SerializeField] private float FOV;
    [SerializeField] private float followCamDistance;
    [SerializeField] private float followCamOffset;

    BoxCollider box;

    private CinemachinePositionComposer positionComposer;

    void Start()
    {
        g = Global.Instance;
    }

    private void Awake()
    {
        box = GetComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = boxSize;
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, boxSize);
    }


    private void OnTriggerEnter(Collider other)
    {
        if(staticCam)
        {
            if (other.CompareTag("Player"))
            {
                cineCam.Priority = 11;
            }
        }
        else
        {
            //Apply New Settings if they are not 0
            if (FOV != 0)
                g.camera_manager.followCam.Lens.FieldOfView = FOV;
            if(followCamDistance != 0)
                g.camera_manager.followCamSettings.CameraDistance = followCamDistance;
            if(followCamOffset != 0)
                g.camera_manager.followCamSettings.TargetOffset.x = followCamOffset;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(resetOnExit)
        {
            if (staticCam)
            {
                if (other.CompareTag("Player"))
                {
                    cineCam.Priority = 9;
                }
            }
            else
            {
                //Revert of Default Settings
                g.camera_manager.followCam.Lens.FieldOfView = g.camera_manager.defaultFOV;
                g.camera_manager.followCamSettings.CameraDistance = g.camera_manager.defaultFollowCamDistance;
                g.camera_manager.followCamSettings.TargetOffset.x = g.camera_manager.defaultOffset;
            }
        }
    }
}
