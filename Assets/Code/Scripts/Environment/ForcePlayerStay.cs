using NUnit.Framework;
using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

public class ForcePlayerStay : MonoBehaviour
{
    Global g;

    public List<Enemy> enemies;

    private BoxCollider bCollider;

    public BoxCollider leftBounds;
    public BoxCollider rightBounds;
    void Start()
    {
        g = Global.Instance;
        bCollider = GetComponent<BoxCollider>();
        leftBounds.gameObject.SetActive(false);
        rightBounds.gameObject.SetActive(false);    
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            Invoke("SpawnBounds", 1f);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (enemies.Count > 0)
            {
            }
            else
            {
                Destroy(gameObject);
            }  
        }

    }

    // Update is called once per frame
    void Update()
    {
        if(enemies.Count > 0)
        {
            foreach(Enemy e in enemies)
            {
                if(!e.gameObject.activeSelf)
                {
                    enemies.Remove(e);
                }
            }
        }
    }

    private void SpawnBounds()
    {
        Debug.Log("Spawned Bounds!");
        leftBounds.gameObject.SetActive(true);
        rightBounds.gameObject.SetActive(true);
    }
}
