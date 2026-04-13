using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class TriggerCutscene : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cutCam;
    public float resetTime;

    private void OnTriggerEnter(Collider other)
    {
        cutCam.Priority = 11;
        StartCoroutine(ResetPrio());
    }

    private IEnumerator ResetPrio()
    {
        yield return new WaitForSeconds(resetTime);
        cutCam.Priority = 9;
    }
}
