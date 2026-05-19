using UnityEngine;

public class UpdateSpawnPoint : MonoBehaviour
{
    Global g;
    public GameObject debugSpawnPos;
    public GameObject updatedSpawnPos;

    static bool updated = false;
    void Start()
    {
        g = Global.Instance;
        debugSpawnPos = GameObject.Find("SpawnPos");

        if(updated)
        {
            debugSpawnPos.transform.position = updatedSpawnPos.transform.position;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            updated = true;
            debugSpawnPos.transform.position = updatedSpawnPos.transform.position;
        }
    }
}
