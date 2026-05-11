using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using UnityEngine.Splines;
public class CameraPan : MonoBehaviour
{
    Global g;
    public CinemachineSplineDolly splineCam;
    public CinemachineCamera cineCam;
    BoxCollider panCollider;

    public float duration;
    public float blendTime;
    public float endDelay;

    private bool isMoving = false;

    private float currentTime;

    static bool panUsed = false;

    private void Start()
    {
        if(panUsed)
        {
            Destroy(gameObject);
        }
        g = Global.Instance;
        splineCam.PositionUnits = PathIndexUnit.Normalized;
        splineCam.CameraPosition = 0f;
        panCollider  = GetComponent<BoxCollider>();
    }
    private void Update()
    {
        if (!isMoving) return;

        currentTime += Time.deltaTime;

        float normalizedPostion = Mathf.Clamp01(currentTime / duration);
        
        splineCam.CameraPosition = normalizedPostion;

        if(normalizedPostion >= 1f)
        {
            StartCoroutine(EndDelay());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            StartCoroutine(DelayStart());
            panCollider.enabled = false;
        } 
    }

    private void StartMoving()
    {
        g.player_stateManager.FreezePlayer();
        cineCam.Priority = 20;
        currentTime = 0f;
        isMoving = true;
    }

    private void StopMoving()
    {
        cineCam.Priority = 9;
        isMoving = false;
        g.player_stateManager.UnfreezePlayer();
        panUsed = true;
        Destroy(gameObject);
    }

    private IEnumerator DelayStart()
    {
        
        yield return new WaitForSeconds(blendTime);
        StartMoving();
    }

    private IEnumerator EndDelay()
    {
        yield return new WaitForSeconds(endDelay);
        StopMoving();
    }
}
