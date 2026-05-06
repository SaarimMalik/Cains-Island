using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using UnityEngine.Splines;
public class CameraPan : MonoBehaviour
{
    Global g;
    public CinemachineSplineDolly splineCam;
    public CinemachineCamera cineCam;
<<<<<<< Updated upstream
=======
    BoxCollider panCollider;
>>>>>>> Stashed changes

    public float duration;
    public float blendTime;
    public float endDelay;

    private bool isMoving = false;

    private float currentTime;

    private void Start()
    {
        g = Global.Instance;
        splineCam.PositionUnits = PathIndexUnit.Normalized;
        splineCam.CameraPosition = 0f;
<<<<<<< Updated upstream
=======
        panCollider  = GetComponent<BoxCollider>();
>>>>>>> Stashed changes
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
<<<<<<< Updated upstream
=======
            panCollider.enabled = false;
>>>>>>> Stashed changes
        } 
    }

    private void StartMoving()
    {
        cineCam.Priority = 20;
        currentTime = 0f;
        isMoving = true;
        g.player_stateManager.FreezePlayer();
    }

    private void StopMoving()
    {
        cineCam.Priority = 0;
        isMoving = false;
        g.player_stateManager.UnfreezePlayer();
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
