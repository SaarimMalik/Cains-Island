using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class ForcePlayerStayDialogue : MonoBehaviour
{
    Global g;

    private BoxCollider bCollider;
    [HideInInspector] public bool dialogeDone = false;
    public bool activeFromStart = false;
    public BoxCollider leftBounds;
    public BoxCollider rightBounds;

    public GameObject roomObject;
    private BoxCollider roomCollider;

    void Start()
    {
        g = Global.Instance;
        bCollider = GetComponent<BoxCollider>();
        if(activeFromStart)
        {
            leftBounds.gameObject.SetActive(true);
            rightBounds.gameObject.SetActive(true);
        }
        else
        {
            leftBounds.gameObject.SetActive(false);
            rightBounds.gameObject.SetActive(false);
        }
        roomCollider = roomObject.GetComponent<BoxCollider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            SpawnBounds();
            Invoke("ConfineCam", 1f);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            if (dialogeDone)
            {
                CinemachineConfiner3D camBounds = g.followCam.GetComponent<CinemachineConfiner3D>();
                camBounds.BoundingVolume = roomCollider;
                gameObject.SetActive(false);
            }
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if(dialogeDone)
        {

            Destroy(gameObject);
        }
    }

    private void SpawnBounds()
    {
        Debug.Log("Spawned Bounds!");
        leftBounds.gameObject.SetActive(true);
        rightBounds.gameObject.SetActive(true);
    }

    private void ConfineCam()
    {
        CinemachineConfiner3D camBounds = g.followCam.GetComponent<CinemachineConfiner3D>();

        camBounds.BoundingVolume = bCollider;
    }
}
