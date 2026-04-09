using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public Transform debugSpawnPosition;

    [HideInInspector] public Transform loadZonesParent;
    [HideInInspector] public Transform roomCornersParent;
    [HideInInspector] public Transform airNodesParent;

    [HideInInspector] public LoadZone[] loadZones;

    [HideInInspector] public RoomCorner[] roomCorners;

    [HideInInspector] public List<Vector2Int> leftEdges = new List<Vector2Int>();
    [HideInInspector] public List<Vector2Int> bottomEdges = new List<Vector2Int>();
    [HideInInspector] public List<Vector2Int> rightEdges = new List<Vector2Int>();
    [HideInInspector] public List<Vector2Int> topEdges = new List<Vector2Int>();

    public PathNode[] groundNodes;
    public PathNode[] airNodes;

    public Enemy[] enemiesInRoom;

    private void Awake()
    {
        loadZonesParent = transform.GetChild(0);
        roomCornersParent = transform.GetChild(1);
        airNodesParent = transform.GetChild(2);

        loadZones = loadZonesParent.GetComponentsInChildren<LoadZone>();

        roomCorners = roomCornersParent.GetComponentsInChildren<RoomCorner>();

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        enemiesInRoom = new Enemy[enemies.Length];

        for (int i = 0; i < enemies.Length; i++)
        {
            enemiesInRoom[i] = enemies[i].GetComponent<Enemy>();
        }

        Corner lastCorner = Corner.None;

        for (int i = 0; i < roomCorners.Length; i++)
        {
            Corner currentCorner = Corner.None;

            currentCorner = roomCorners[i].cornerType;

            int previousIndex = i - 1;

            if (lastCorner == Corner.None)
            {
                lastCorner = roomCorners[roomCorners.Length - 1].cornerType;
                previousIndex = roomCorners.Length - 1;
            }

            if ((currentCorner == Corner.TopLeft || currentCorner == Corner.BottomLeft)
                && (lastCorner == Corner.TopLeft || lastCorner == Corner.BottomLeft)) // Left edge
            {
                int topIndex = previousIndex;
                int bottomIndex = i;
                if (currentCorner == Corner.TopLeft)
                {
                    topIndex = i;
                    bottomIndex = previousIndex;
                }

                leftEdges.Add(new Vector2Int(topIndex, bottomIndex));
            }
            else if ((currentCorner == Corner.BottomLeft || currentCorner == Corner.BottomRight)
                && (lastCorner == Corner.BottomLeft || lastCorner == Corner.BottomRight)) // Bottom edge
            {
                int leftIndex = previousIndex;
                int rightIndex = i;
                if (currentCorner == Corner.BottomLeft)
                {
                    leftIndex = i;
                    rightIndex = previousIndex;
                }

                bottomEdges.Add(new Vector2Int(leftIndex, rightIndex));
            }
            else if ((currentCorner == Corner.TopRight || currentCorner == Corner.BottomRight)
                && (lastCorner == Corner.TopRight || lastCorner == Corner.BottomRight)) // Right edge
            {
                int topIndex = previousIndex;
                int bottomIndex = i;
                if (currentCorner == Corner.TopRight)
                {
                    topIndex = i;
                    bottomIndex = previousIndex;
                }

                rightEdges.Add(new Vector2Int(topIndex, bottomIndex));
            }
            else if ((currentCorner == Corner.TopRight || currentCorner == Corner.TopLeft) // Top edge
                && (lastCorner == Corner.TopRight || lastCorner == Corner.TopLeft))
            {
                int leftIndex = previousIndex;
                int rightIndex = i;
                if (currentCorner == Corner.TopLeft)
                {
                    leftIndex = i;
                    rightIndex = previousIndex;
                }

                topEdges.Add(new Vector2Int(leftIndex, rightIndex));
            }

            lastCorner = currentCorner;
        }

        airNodes = new PathNode[airNodesParent.childCount];
        for (int i = 0; i < airNodes.Length; i++)
        {
            airNodes[i] = new PathNode();
            airNodes[i].position = airNodesParent.GetChild(i).position;
            airNodes[i].airNode = true;
        }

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
