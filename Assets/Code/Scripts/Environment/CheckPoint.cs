using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckPoint : MonoBehaviour
{
    Global g;
    void Start()
    {
        g = Global.Instance;
        if (!g.respawn_manager.respawnPoints.Contains(gameObject))  //register to manager
        {
            g.respawn_manager.respawnPoints.Add(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            g.respawnPos = transform.position;
            g.respawnScene = SceneManager.GetActiveScene().name;    //update scene & spawnpoint
            gameObject.SetActive(false);
        }
    }

   
}
