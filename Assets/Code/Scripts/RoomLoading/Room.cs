using UnityEngine;

public class Room : MonoBehaviour
{
    [HideInInspector] public LoadZone[] loadZones;

    private void Awake()
    {
        loadZones = transform.GetChild(0).GetComponentsInChildren<LoadZone>();
    }
}
