using UnityEngine;
using UnityEditor;
using NUnit.Framework;
using System.Collections.Generic;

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

    [MenuItem("Tools/Generate Nodes")]
    public static void ShowWindow()
    {
        GetWindow<GenerateNodes>("Generate Nodes");
    }

    private void OnGUI()
    {
        GUILayout.Label("Generate nodes for enemy pathfinding", EditorStyles.boldLabel);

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

        airNodeParent = GameObject.FindGameObjectWithTag("Room").transform.GetChild(2);
        FindTerrain();

        float maxYTracker = 0f;
        float minYTracker = 0f;
        float maxXTracker = 0f;
        float minXTracker = 0f;

        List<Vector3> pointsToSpawnNodeAt = new List<Vector3>();

        // AIR NODES:
        foreach (BoxCollider block in terrain)
        {
            Bounds b = block.bounds;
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

            // Corners:
            Vector3[] corners = new Vector3[4];

            corners[0] = new Vector3(min.x - (minimumWallDistance + MARGIN), min.y - (minimumWallDistance + MARGIN));
            corners[1] = new Vector3(min.x - (minimumWallDistance + MARGIN), max.y + (minimumWallDistance + MARGIN));
            corners[2] = new Vector3(max.x + (minimumWallDistance + MARGIN), min.y - (minimumWallDistance + MARGIN));
            corners[3] = new Vector3(max.x + (minimumWallDistance + MARGIN), max.y + (minimumWallDistance + MARGIN));

            foreach (Vector3 corner in corners)
            {
                if (IsNodeValid(corner, null))
                {
                    pointsToSpawnNodeAt.Add(corner);
                }
            }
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

                if (IsNodeValid(airPoint, pointsToSpawnNodeAt))
                {
                    pointsToSpawnNodeAt.Add(airPoint);
                }
            }
        }

        // SPAWNING:
        foreach (Vector3 point in pointsToSpawnNodeAt)
        {
            GameObject node = (GameObject)PrefabUtility.InstantiatePrefab(nodePrefab);
            node.transform.position = point;
        }
    }

    private bool IsNodeValid(Vector3 node, List<Vector3> otherNodes)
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

        foreach (BoxCollider block in terrain)
        {
            if (IsPointInBoxCollider(node, block, minimumWallDistance))
            {
                return false;
            }
        }

        return true;
    }

    private void FindTerrain()
    {
        int groundLayer = LayerMask.NameToLayer("Ground");

        BoxCollider[] initialColliders = FindObjectsByType<BoxCollider>(FindObjectsSortMode.None);
        List<BoxCollider> colliders = new List<BoxCollider>();

        foreach (BoxCollider collider in initialColliders)
        {
            if (collider.gameObject.layer == groundLayer && collider.enabled && !collider.isTrigger)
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
