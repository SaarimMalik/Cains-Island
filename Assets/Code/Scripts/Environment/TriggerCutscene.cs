using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class TriggerCutscene : MonoBehaviour
{
    Global g;

    
    [SerializeField] private CinemachineCamera cutCam;
    public float resetTime;

    private void Start()
    {
        g = Global.Instance;
    }

    private void OnTriggerEnter(Collider other)
    {
        cutCam.Priority = 11;
        g.player_movement.Freeze(true);
        g.player_shoot.Freeze(true);
        StartCoroutine(ResetPrio());
    }

    private IEnumerator ResetPrio()
    {
        yield return new WaitForSeconds(resetTime);
        cutCam.Priority = 9;

        g.player_movement.Freeze(false);
        g.player_shoot.Freeze(false);
        gameObject.SetActive(false);
    }
}
