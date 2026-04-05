using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public Transform debugSpawnPosition;

    [HideInInspector] public LoadZone[] loadZones;

    [HideInInspector] public RoomCorner[] roomCorners;

    [HideInInspector] public List<Vector2Int> leftEdges = new List<Vector2Int>();
    [HideInInspector] public List<Vector2Int> bottomEdges = new List<Vector2Int>();
    [HideInInspector] public List<Vector2Int> rightEdges = new List<Vector2Int>();
    [HideInInspector] public List<Vector2Int> topEdges = new List<Vector2Int>();

    public PathNode[] groundNodes;
    public PathNode[] airNodes;

    private void Awake()
    {
        loadZones = transform.GetChild(0).GetComponentsInChildren<LoadZone>();

        roomCorners = transform.GetChild(1).GetComponentsInChildren<RoomCorner>();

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

            Debug.Log(lastCorner + ", " + currentCorner);

            lastCorner = currentCorner;
        }
    }
}
