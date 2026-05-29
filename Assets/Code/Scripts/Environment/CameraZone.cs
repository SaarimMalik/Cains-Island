using System.Collections;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Splines.Interpolators;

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
    [SerializeField] private float lerpSpeed;

    [SerializeField] private bool allowFollow = false;
    [SerializeField] private float followDistance;

    BoxCollider box;
    private Coroutine lerpRoutine;
    private Coroutine distanceRoutine;
    private Coroutine offsetRoutine;

    void Start()
    {
        g = Global.Instance;
        cineCam.Priority = 0;
    }

    private void Awake()
    {
        box = GetComponent<BoxCollider>();
        box.isTrigger = true;
        //box.size = boxSize;
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, boxSize);
    }


    private void OnTriggerEnter(Collider other)
    {
        
        if(other.CompareTag("Player"))
        {
            if (staticCam)
            {
                cineCam.Priority = 11;
            }
            else
            {
                //Apply New Settings if they are not 0
                if (FOV != 0)
                {
                    if (lerpRoutine != null) StopCoroutine(lerpRoutine);
                    lerpRoutine = StartCoroutine(LerpFOV(FOV));

                }

                if (followCamDistance != 0)
                {
                    if (distanceRoutine != null) StopCoroutine(distanceRoutine);
                    distanceRoutine = StartCoroutine(LerpDistance(followCamDistance));
                }
                if (followCamOffset != 0)
                {
                    if (offsetRoutine != null) StopCoroutine(offsetRoutine);
                    offsetRoutine = StartCoroutine(LerpOffset(followCamOffset));
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            if (resetOnExit)
            {
                if (staticCam)
                {
                    cineCam.Priority = 9;
                }
                else
                {
                    //Revert of Default Settings
                    if (lerpRoutine != null) StopCoroutine(lerpRoutine);
                    lerpRoutine = StartCoroutine(LerpFOV(g.camera_manager.defaultFOV));
                    if (distanceRoutine != null) StopCoroutine(distanceRoutine);
                    distanceRoutine = StartCoroutine(LerpDistance(g.camera_manager.defaultFollowCamDistance));
                    if (offsetRoutine != null) StopCoroutine(offsetRoutine);
                    offsetRoutine = StartCoroutine(LerpOffset(g.camera_manager.defaultOffset));
                }
            }
        }
    }

    private IEnumerator LerpFOV(float target)
    {
        while (Mathf.Abs(g.camera_manager.followCam.Lens.FieldOfView - target) > 0.09f)
        {
            LensSettings lens = g.camera_manager.followCam.Lens;
            lens.FieldOfView = Mathf.Lerp(lens.FieldOfView, target, lerpSpeed * Time.deltaTime);
            g.camera_manager.followCam.Lens = lens;
            yield return null;
        }
        // snap to exact target when close enough
        LensSettings finalLens = g.camera_manager.followCam.Lens;
        finalLens.FieldOfView = target;
        g.camera_manager.followCam.Lens = finalLens;
    }

    private IEnumerator LerpDistance(float target)
    {
        while (Mathf.Abs(g.camera_manager.followCamSettings.CameraDistance - target) > 0.09f)
        {
            float cm = g.camera_manager.followCamSettings.CameraDistance;
            g.camera_manager.followCamSettings.CameraDistance = Mathf.Lerp(cm, target, lerpSpeed * Time.deltaTime);
            yield return null;
        }
        // snap to exact target when close enough
        g.camera_manager.followCamSettings.CameraDistance = target;
    }

    private IEnumerator LerpOffset(float target)
    {
        while (Mathf.Abs(g.camera_manager.followCamSettings.TargetOffset.x - target) > 0.09f)
        {
            float co = g.camera_manager.followCamSettings.TargetOffset.x;
            g.camera_manager.followCamSettings.TargetOffset.x = Mathf.Lerp(co, target, lerpSpeed * Time.deltaTime);
            yield return null;
        }
        // snap to exact target when close enough
        g.camera_manager.followCamSettings.TargetOffset.x = target;
    }
}
