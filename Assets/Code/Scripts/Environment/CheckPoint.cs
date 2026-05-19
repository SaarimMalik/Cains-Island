using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckPoint : MonoBehaviour
{
    Global g;
    static bool activated = false;
    void Start()
    {
        g = Global.Instance;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            g.respawnPos = transform.position;
            g.respawnScene = SceneManager.GetActiveScene().name;    //update scene & spawnpoint
            activated = true;
        }
    }

    private void Update()
    {
        if(activated)
        {
            Destroy(this);
        }
    }
}
