using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;
using System.Linq;

public class RespawnManager : MonoBehaviour
{
    Global g;

    public List<GameObject> respawnPoints;
    void Start()
    {
        g = Global.Instance;
    }

    public void ResetCheckpoints()  //call when exiting a scene
    {

            foreach (GameObject rp in respawnPoints)
            {
                rp.SetActive(true);
            }
        

        respawnPoints.Clear();
    }

    public void ClearCheckPoints()
    {
        respawnPoints.Clear();
    }
}
