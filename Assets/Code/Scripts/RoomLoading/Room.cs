using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public Transform debugSpawnPosition;

    [HideInInspector] public Transform loadZonesParent;
    [HideInInspector] public Transform airNodesParent;

    [HideInInspector] public LoadZone[] loadZones;

    public PathNode[] groundNodes;
    public PathNode[] airNodes;

    public Enemy[] enemiesInRoom;

    public bool persistentObjectsInitialized = false;
    public List<GameObject> persistentObjects = new List<GameObject>();

    public Music roomAudio;

    private void Awake()
    {
        loadZonesParent = transform.GetChild(0);
        airNodesParent = transform.GetChild(1);

        loadZones = loadZonesParent.GetComponentsInChildren<LoadZone>();

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        enemiesInRoom = new Enemy[enemies.Length];

        for (int i = 0; i < enemies.Length; i++)
        {
            enemiesInRoom[i] = enemies[i].GetComponent<Enemy>();
        }

        SetAirNodes();

        SetGroundNodes();
    }

    private void SetAirNodes()
    {
        Vector2[] airNodePositions = new Vector2[airNodesParent.childCount];

        airNodes = new PathNode[airNodesParent.childCount];
        for (int i = 0; i < airNodes.Length; i++)
        {
            airNodes[i] = new PathNode();
            airNodes[i].position = airNodesParent.GetChild(i).position;
            airNodePositions[i] = airNodes[i].position;
            airNodes[i].airNode = true;
        }

        for (int i = 0; i < airNodes.Length; i++)
        {
            PathNode node = airNodes[i];

            List<PathNode> neighbors = new List<PathNode>();

            for (int j = 0; j < airNodes.Length; j++)
            {
                PathNode potentialNeighbor = airNodes[j];

                if (Vector3.Distance(node.position, potentialNeighbor.position) < 3.5f)
                {
                    neighbors.Add(potentialNeighbor);
                }
            }

            node.airNodeNeighbors = neighbors.ToArray();
        }
    }

    private void SetGroundNodes()
    {
        GameObject[] nodesInScene = GameObject.FindGameObjectsWithTag("Node");
        List<Transform> groundNodeList = new List<Transform>();

        for (int i = 0; i < nodesInScene.Length; i++)
        {
            if (nodesInScene[i].transform.parent == airNodesParent)
                continue;

            groundNodeList.Add(nodesInScene[i].transform);
        }

        groundNodes = new PathNode[groundNodeList.Count];
        for (int i = 0; i < groundNodeList.Count; i++)
        {
            groundNodes[i] = new PathNode();
            groundNodes[i].position = groundNodeList[i].position;
            groundNodes[i].airNode = false;
        }
    }
}
