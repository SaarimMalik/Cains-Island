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

    public PathNode[][][] airNodesGroupedUp;
    public Rect[] airNodeFirstLayerRects;
    public Rect[][] airNodeSecondLayerRects;

    public Enemy[] enemiesInRoom;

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
        airNodes = new PathNode[airNodesParent.childCount];
        for (int i = 0; i < airNodes.Length; i++)
        {
            airNodes[i] = new PathNode();
            airNodes[i].position = airNodesParent.GetChild(i).position;
            airNodes[i].airNode = true;
        }

        float firstLayerWidth = 32f;
        float secondLayerWidth = 8f;

        List<Vector2> firstLayerPositions = new List<Vector2>();
        List<int> firstLayerIndexes = new List<int>();

        List<Vector2> secondLayerPositions = new List<Vector2>();
        List<int> secondLayerIndexes = new List<int>();

        for (int i = 0; i < airNodes.Length; i++)
        {
            Vector2 pos = airNodes[i].position;

            int fx = Mathf.FloorToInt(pos.x / firstLayerWidth);
            int fy = Mathf.FloorToInt(pos.y / firstLayerWidth);

            Vector2 firstLayerPos = new Vector2(fx * firstLayerWidth + firstLayerWidth * 0.5f,
                fy * firstLayerWidth + firstLayerWidth * 0.5f);

            firstLayerPositions.Add(firstLayerPos);
            firstLayerIndexes.Add(i);

            int sx = Mathf.FloorToInt(pos.x / secondLayerWidth);
            int sy = Mathf.FloorToInt(pos.y / secondLayerWidth);

            Vector2 secondLayerPos = new Vector2(sx * secondLayerWidth + secondLayerWidth * 0.5f,
                sy * secondLayerWidth + secondLayerWidth * 0.5f);

            secondLayerPositions.Add(secondLayerPos);
            secondLayerIndexes.Add(i);
        }

        List<Vector2> uniqueFirstLayer = new List<Vector2>();

        foreach (Vector2 pos in firstLayerPositions)
        {
            if (!uniqueFirstLayer.Contains(pos))
                uniqueFirstLayer.Add(pos);
        }

        airNodesGroupedUp = new PathNode[uniqueFirstLayer.Count][][];

        for (int i = 0; i < uniqueFirstLayer.Count; i++)
        {
            Vector2 firstPos = uniqueFirstLayer[i];

            List<int> nodesInFirstLayer = new List<int>();

            for (int j = 0; j < firstLayerPositions.Count; j++)
            {
                if (firstLayerPositions[j] == firstPos)
                {
                    nodesInFirstLayer.Add(firstLayerIndexes[j]);
                }
            }

            List<Vector2> uniqueSecondLayer = new List<Vector2>();

            foreach (int nodeIndex in nodesInFirstLayer)
            {
                Vector2 secondPos = secondLayerPositions[nodeIndex];

                if (!uniqueSecondLayer.Contains(secondPos))
                    uniqueSecondLayer.Add(secondPos);
            }

            airNodesGroupedUp[i] = new PathNode[uniqueSecondLayer.Count][];

            for (int j = 0; j < uniqueSecondLayer.Count; j++)
            {
                Vector2 secondPos = uniqueSecondLayer[j];

                List<PathNode> nodes = new List<PathNode>();

                foreach (int nodeIndex in nodesInFirstLayer)
                {
                    if (secondLayerPositions[nodeIndex] == secondPos)
                    {
                        nodes.Add(airNodes[nodeIndex]);
                    }
                }

                airNodesGroupedUp[i][j] = nodes.ToArray();
            }
        }

        airNodeFirstLayerRects = new Rect[airNodesGroupedUp.Length];
        airNodeSecondLayerRects = new Rect[airNodesGroupedUp.Length][];

        for (int i = 0; i < airNodesGroupedUp.Length; i++)
        {
            Vector2 samplePos = airNodesGroupedUp[i][0][0].position;

            int fx = Mathf.FloorToInt(samplePos.x / firstLayerWidth);
            int fy = Mathf.FloorToInt(samplePos.y / firstLayerWidth);

            Vector2 firstCenter = new Vector2(
                fx * firstLayerWidth + firstLayerWidth * 0.5f,
                fy * firstLayerWidth + firstLayerWidth * 0.5f
            );

            airNodeFirstLayerRects[i] = new Rect(
                firstCenter - Vector2.one * (firstLayerWidth * 0.5f),
                new Vector2(firstLayerWidth, firstLayerWidth)
            );

            airNodeSecondLayerRects[i] = new Rect[airNodesGroupedUp[i].Length];

            for (int j = 0; j < airNodesGroupedUp[i].Length; j++)
            {
                Vector2 secondSamplePos = airNodesGroupedUp[i][j][0].position;

                int sx = Mathf.FloorToInt(secondSamplePos.x / secondLayerWidth);
                int sy = Mathf.FloorToInt(secondSamplePos.y / secondLayerWidth);

                Vector2 secondCenter = new Vector2(
                    sx * secondLayerWidth + secondLayerWidth * 0.5f,
                    sy * secondLayerWidth + secondLayerWidth * 0.5f
                );

                airNodeSecondLayerRects[i][j] = new Rect(
                    secondCenter - Vector2.one * (secondLayerWidth * 0.5f),
                    new Vector2(secondLayerWidth, secondLayerWidth)
                );
            }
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
