using UnityEngine;
using UnityEditor;
using NUnit.Framework;
using System.Collections.Generic;

public class GenerateNodes : EditorWindow
{
    private GameObject nodePrefab;

    private Transform airNodeParent;
    private MeshCollider[] terrain;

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

        Debug.Log(terrain.Length);

        if (terrain.Length < 4)
            return;

        float maxYTracker = -1000f;
        float minYTracker = 1000f;
        float maxXTracker = -1000f;
        float minXTracker = 1000f;

        List<Vector3> pointsToSpawnNodeAt = new List<Vector3>();

        foreach (MeshCollider meshCollider in terrain)
        {
            Bounds b = meshCollider.bounds;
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

                Debug.Log(airPoint);

                if (IsNodeValid(airPoint, pointsToSpawnNodeAt))
                {
                    AddUnique(pointsToSpawnNodeAt, airPoint);
                }
            }
        }

        foreach (Vector3 point in pointsToSpawnNodeAt)
        {
            GameObject node = (GameObject)PrefabUtility.InstantiatePrefab(nodePrefab);
            node.transform.position = point;
        }
    }

    private bool IsNodeValid(Vector3 node, List<Vector3> otherNodes)
    {
        float minNodeDistSqr = minimumNodeDistance * minimumNodeDistance;
        float minWallDistSqr = minimumWallDistance * minimumWallDistance;

        if (otherNodes != null)
        {
            foreach (Vector3 otherNode in otherNodes)
            {
                if ((node - otherNode).sqrMagnitude < minNodeDistSqr)
                {
                    return false;
                }
            }
        }

        foreach (MeshCollider col in terrain)
        {
            col.convex = true;
            Vector3 closestPoint = col.ClosestPoint(node);
            col.convex = false;

            float distSqr = (closestPoint - node).sqrMagnitude;

            if (distSqr < minWallDistSqr)
            {
                return false;
            }
        }

        return true;
    }

    private void AddUnique(List<Vector3> list, Vector3 value)
    {
        float epsilon = 0.001f;

        foreach (Vector3 existing in list)
        {
            if ((existing - value).sqrMagnitude < epsilon * epsilon)
            {
                return;
            }
        }

        list.Add(value);
    }

    private void FindTerrain()
    {
        int groundLayer = LayerMask.NameToLayer("Ground");

        MeshCollider[] initialColliders = FindObjectsByType<MeshCollider>(FindObjectsSortMode.None);
        List<MeshCollider> colliders = new List<MeshCollider>();

        foreach (MeshCollider collider in initialColliders)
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
