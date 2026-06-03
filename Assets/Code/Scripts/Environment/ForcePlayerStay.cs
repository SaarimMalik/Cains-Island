using NUnit.Framework;
using System.Collections.Generic;
using System.Data.Common;
using Unity.Cinemachine;
using UnityEngine;

public class ForcePlayerStay : MonoBehaviour
{
    Global g;

    public List<Enemy> enemies;

    private BoxCollider bCollider;

    private bool boundsSpawned = false;

    public BoxCollider leftBounds;
    public BoxCollider rightBounds;
    [SerializeField] private MagicCircle leftCircle;
    [SerializeField] private MagicCircle rightCircle;

    public GameObject roomObject;
    private BoxCollider roomCollider;
    void Start()
    {
        if(boundsSpawned)
            gameObject.SetActive(false);

        g = Global.Instance;
        bCollider = GetComponent<BoxCollider>();
        leftBounds.gameObject.SetActive(false);
        rightBounds.gameObject.SetActive(false);

        roomCollider = roomObject.GetComponent<BoxCollider>();

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            SpawnBounds();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(boundsSpawned)   //remove enemies if they are killed
        {
            List<Enemy> toRemove = new List<Enemy>();
            if (enemies.Count > 0)
            {
                foreach (Enemy e in enemies)
                {
                    if (!e.gameObject.activeSelf)
                    {
                        toRemove.Add(e);
                    }
                }
            }

            foreach (var e in toRemove)
                enemies.Remove(e);
        }

        if(enemies.Count <= 0 && boundsSpawned)
        {

            leftCircle.DespawnCircle(true);
            rightCircle.DespawnCircle(false);
            Invoke(nameof(DespawnZone), 2f);
        }
        
    }

    private void DespawnZone()
    {
        gameObject.SetActive(false );   
    }

    private void SpawnBounds()
    {
        //Debug.Log("Spawned Bounds!");
        leftBounds.gameObject.SetActive(true);
        rightBounds.gameObject.SetActive(true);

        leftCircle.SpawnCircle(true);
        rightCircle.SpawnCircle(true);

        boundsSpawned = true;
    }
}
