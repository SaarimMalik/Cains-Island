using UnityEngine;
using UnityEditor;
using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using System;

public class GenerateNodes : EditorWindow
{
    private GameObject nodePrefab;

    private Transform airNodeParent;
    private BoxCollider[] terrain;

    private float minimumNodeDistance = 2f;
    private float minimumWallDistance = 1f;
    private const float MARGIN = 0.05f;

    private float roomMaxY;
    private float roomMinY;
    private float roomMaxX;
    private float roomMinX;

    [MenuItem("Tools/Pathfinding/Generate Nodes")]
    public static void ShowWindow()
    {
        GetWindow<GenerateNodes>("Generate Nodes");
    }

    private void OnGUI()
    {
        GUILayout.Label("Generate nodes for enemy pathfinding:", EditorStyles.boldLabel);

        nodePrefab = (GameObject)EditorGUILayout.ObjectField("Node Prefab:", nodePrefab, typeof(GameObject), false);

        minimumNodeDistance = EditorGUILayout.FloatField("Minimum Node Distance:", minimumNodeDistance);
        minimumWallDistance = EditorGUILayout.FloatField("Minimum Wall Distance", minimumWallDistance);

        GUILayout.Space(10);

        if (GUILayout.Button("Confirm"))
        {
            Generate();
        }
    }

    private void Generate()
    {
        ClearNodes();

        airNodeParent = GameObject.FindGameObjectWithTag("Room").transform.GetChild(1);
        FindTerrain();

        Debug.Log(terrain.Length);

        if (terrain.Length < 4)
            return;

        float maxYTracker = -1000f;
        float minYTracker = 1000f;
        float maxXTracker = -1000f;
        float minXTracker = 1000f;

        List<Vector3> pointsToSpawnNodeAt = new List<Vector3>();

        // AIR NODES:

        foreach (BoxCollider boxCollider in terrain)
        {
            Bounds b = boxCollider.bounds;
            Vector3 min = b.min;
            Vector3 max = b.max;

            if (min.x < minXTracker)
                minXTracker = min.x;
            if (max.x > maxXTracker)
                maxXTracker = max.x;
            if (min.y < minYTracker)
                minYTracker = min.y;
            if (max.y > maxYTracker)
                maxYTracker = max.y;
        }

        roomMaxY = maxYTracker;
        roomMinY = minYTracker;
        roomMaxX = maxXTracker;
        roomMinX = minXTracker;

        int xIterations = Mathf.CeilToInt(Mathf.Abs(roomMaxX - roomMinX) / minimumNodeDistance);
        int yIterations = Mathf.CeilToInt(Mathf.Abs(roomMaxY - roomMinY) / minimumNodeDistance);

        for (int x = 0; x < xIterations; x++)
        {
            for (int y = 0; y < yIterations; y++)
            {
                Vector3 airPoint = new Vector3(roomMinX + (x * minimumNodeDistance), roomMinY + (y * minimumNodeDistance));

                if (IsAirNodeValid(airPoint, pointsToSpawnNodeAt))
                {
                    pointsToSpawnNodeAt.Add(airPoint);
                }
            }
        }

        foreach (Vector3 point in pointsToSpawnNodeAt)
        {
            GameObject node = (GameObject)PrefabUtility.InstantiatePrefab(nodePrefab);
            node.transform.position = point;
            node.transform.parent = airNodeParent;
        }

        pointsToSpawnNodeAt.Clear();

        // GROUND NODES:

        List<BoxCollider> collidersForEachPoint = new List<BoxCollider>();

        foreach (BoxCollider boxCollider in terrain)
        {
            float y = boxCollider.bounds.max.y;
            float minX = boxCollider.bounds.min.x;
            float maxX = boxCollider.bounds.max.x;

            Vector3 minNode = new Vector3(minX, y);
            Vector3 maxNode = new Vector3(maxX, y);

            List<Vector3> pointsForThisCollider = new List<Vector3>();

            if (IsGroundNodeValid(minNode, pointsForThisCollider, boxCollider))
                pointsForThisCollider.Add(minNode);
            if (IsGroundNodeValid(maxNode, pointsForThisCollider, boxCollider))
                pointsForThisCollider.Add(maxNode);

            int nodesInbetween = Mathf.FloorToInt((maxX - minX) / minimumNodeDistance);
            for (int i = 0; i < nodesInbetween; i++)
            {
                Vector3 groundNode = new Vector3(minX + ((float)i * minimumNodeDistance), y);

                if (IsGroundNodeValid(groundNode, pointsForThisCollider, boxCollider))
                {
                    pointsForThisCollider.Add(groundNode);
                }
            }

            foreach (Vector3 n in pointsForThisCollider)
            {
                pointsToSpawnNodeAt.Add(n);
                collidersForEachPoint.Add(boxCollider);
            }
        }

        List<Vector3> temp = new List<Vector3>();
        foreach (Vector3 p in pointsToSpawnNodeAt)
            temp.Add(p);

        int indexOffset = 0;
        for (int i = 0; i < pointsToSpawnNodeAt.Count; i++)
        {
            Vector3 point = pointsToSpawnNodeAt[i];

            if (!IsPointUnique(temp, point, indexOffset))
            {
                temp.Remove(point);
                collidersForEachPoint.RemoveAt(indexOffset);

                indexOffset--;
            }

            indexOffset++;
        }

        pointsToSpawnNodeAt.Clear();
        foreach (Vector3 p in temp)
            pointsToSpawnNodeAt.Add(p);

        for (int i = 0; i < pointsToSpawnNodeAt.Count; i++)
        {
            Vector3 point = pointsToSpawnNodeAt[i];

            GameObject node = (GameObject)PrefabUtility.InstantiatePrefab(nodePrefab);
            node.transform.position = point;
            node.GetComponent<SpriteRenderer>().color = Color.white;
            node.transform.parent = collidersForEachPoint[i].transform;
        }
    }

    private bool IsPointUnique(List<Vector3> points, Vector3 point, int pointIndex)
    {
        int i = -1;

        foreach (Vector3 otherPoint in points)
        {
            i++;

            if (pointIndex == i)
                continue;

            if (Vector3.Distance(otherPoint, point) < MARGIN)
            {
                return false;
            }
        }

        return true;
    }

    private bool IsGroundNodeValid(Vector3 node, List<Vector3> otherNodes, BoxCollider wallToIgnore)
    {
        if (otherNodes != null)
        {
            foreach (Vector3 otherNode in otherNodes)
            {
                if (Vector3.Distance(node, otherNode) < minimumNodeDistance)
                {
                    return false;
                }
            }
        }

        foreach (BoxCollider col in terrain)
        {
            if (col == wallToIgnore)
                continue;

            if (IsPointInBoxCollider(node, col, 0))
            {
                return false;
            }
        }

        return true;
    }

    private bool IsAirNodeValid(Vector3 node, List<Vector3> otherNodes)
    {
        if (otherNodes != null)
        {
            foreach (Vector3 otherNode in otherNodes)
            {
                if (Vector3.Distance(node, otherNode) < minimumNodeDistance)
                {
                    return false;
                }
            }
        }

        foreach (BoxCollider col in terrain)
        {
            if (IsPointInBoxCollider(node, col, 0f))
            {
                return false;
            }
        }

        return true;
    }

    private void FindTerrain()
    {
        int groundLayer = LayerMask.NameToLayer("Ground");
        int foregroundLayer = LayerMask.NameToLayer("Foreground");

        BoxCollider[] initialColliders = FindObjectsByType<BoxCollider>(FindObjectsSortMode.None);
        List<BoxCollider> colliders = new List<BoxCollider>();

        foreach (BoxCollider collider in initialColliders)
        {
            if ((collider.gameObject.layer == groundLayer || collider.gameObject.layer == foregroundLayer) && collider.enabled && !collider.isTrigger)
            {
                colliders.Add(collider);
            }
        }

        terrain = colliders.ToArray();
    }

    private void ClearNodes()
    {
        GameObject[] nodes = GameObject.FindGameObjectsWithTag("Node");

        foreach (GameObject node in nodes)
        {
            Undo.DestroyObjectImmediate(node);
        }
    }

    private bool IsPointInBoxCollider(Vector3 point, BoxCollider collider, float margin)
    {
        Bounds b = collider.bounds;

        float minX = b.min.x - margin;
        float maxX = b.max.x + margin;
        float minY = b.min.y - margin;
        float maxY = b.max.y + margin;

        return point.x >= minX && point.x <= maxX &&
               point.y >= minY && point.y <= maxY;
    }
}

public class DeleteNodes : EditorWindow
{
    [MenuItem("Tools/Pathfinding/Delete Nodes")]
    public static void ShowWindow()
    {
        GetWindow<DeleteNodes>("Delete Nodes");
    }

    private void OnGUI()
    {
        GUILayout.Label("Delete all enemy pathfinding nodes from scene:", EditorStyles.boldLabel);

        GUILayout.Space(10);

        if (GUILayout.Button("Confirm"))
        {
            Delete();
        }
    }

    private void Delete()
    {
        GameObject[] nodes = GameObject.FindGameObjectsWithTag("Node");

        foreach (GameObject node in nodes)
        {
            Undo.DestroyObjectImmediate(node);
        }
    }
}