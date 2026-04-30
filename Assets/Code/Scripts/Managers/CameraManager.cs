using NUnit.Framework;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    Global g;

    public CinemachineCamera followCam;
    public CinemachinePositionComposer followCamSettings;

    public float defaultFOV;
    public float defaultFollowCamDistance;
    public float defaultOffset;

    void Awake()
    {
        g = Global.Instance;
        defaultFOV = followCam.Lens.FieldOfView;
        defaultFollowCamDistance = followCamSettings.CameraDistance;
        defaultOffset = followCamSettings.TargetOffset.x;
    }

    private void Start()
    {
        
    }

}
