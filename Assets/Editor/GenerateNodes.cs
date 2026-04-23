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
    private MeshCollider[] terrain;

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

        // AIR NODES:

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

        List<MeshCollider> collidersForEachPoint = new List<MeshCollider>();

        foreach (MeshCollider meshCollider in terrain)
        {
            Mesh mesh = meshCollider.sharedMesh;
            //if(mesh == null)
            //    continue; 
            Debug.Log(mesh.name);
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;

            Transform t = meshCollider.transform;

            for (int i = 0; i < triangles.Length; i += 3)
            {
                Vector3 v0 = t.TransformPoint(vertices[triangles[i]]);
                Vector3 v1 = t.TransformPoint(vertices[triangles[i + 1]]);
                Vector3 v2 = t.TransformPoint(vertices[triangles[i + 2]]);

                Vector3 normal = Vector3.Cross(v1 - v0, v2 - v0).normalized;

                if (Vector3.Dot(normal, Vector3.up) > 0.9f)
                {
                    float leftmostX = v0.x;
                    float rightmostX = v0.x;
                    float startY = v0.y;
                    float endY = v0.y;

                    if (v1.x < leftmostX)
                    {
                        leftmostX = v1.x;
                        startY = v1.y;
                    }
                    if (v1.x > rightmostX)
                    {
                        rightmostX = v1.x;
                        endY = v1.y;
                    }

                    if (v2.x < leftmostX)
                    {
                        leftmostX = v2.x;
                        startY = v2.y;
                    }
                    if (v2.x > rightmostX)
                    {
                        rightmostX = v2.x;
                        endY = v2.y;
                    }

                    List<Vector3> groundPoints = new List<Vector3>();

                    Vector3 leftGroundPoint = new Vector3(leftmostX, startY);
                    Vector3 rightGroundPoint = new Vector3(rightmostX, endY);

                    if (IsGroundNodeValid(leftGroundPoint, groundPoints, meshCollider))
                    {
                        groundPoints.Add(leftGroundPoint);

                    }
                    if (IsGroundNodeValid(rightGroundPoint, groundPoints, meshCollider))
                    {
                        groundPoints.Add(rightGroundPoint);
                    }

                    float xCounter = leftmostX;

                    while (xCounter < rightmostX)
                    {
                        float normalizedXCounter = (xCounter - leftmostX) / (rightmostX - leftmostX);
                        Vector3 groundPoint = new Vector3(xCounter, Mathf.Lerp(startY, endY, normalizedXCounter));

                        if (IsGroundNodeValid(groundPoint, groundPoints, meshCollider))
                            groundPoints.Add(groundPoint);

                        xCounter += minimumNodeDistance + MARGIN;
                    }

                    foreach (Vector3 point in groundPoints)
                    {
                        pointsToSpawnNodeAt.Add(point);
                        collidersForEachPoint.Add(meshCollider);
                    }
                }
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

    private bool IsGroundNodeValid(Vector3 node, List<Vector3> otherNodes, MeshCollider wallToIgnore)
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

        foreach (MeshCollider col in terrain)
        {
            if (col == wallToIgnore)
                continue;

            col.convex = true;
            Vector3 closestPoint = col.ClosestPoint(node);
            col.convex = false;

            if (Vector3.Distance(closestPoint, node) <= minimumWallDistance && closestPoint.y >= node.y - MARGIN)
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

        foreach (MeshCollider col in terrain)
        {
            col.convex = true;
            Vector3 closestPoint = col.ClosestPoint(node);
            col.convex = false;

            if (Vector3.Distance(closestPoint, node) <= minimumWallDistance)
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

        MeshCollider[] initialColliders = FindObjectsByType<MeshCollider>(FindObjectsSortMode.None);
        List<MeshCollider> colliders = new List<MeshCollider>();

        foreach (MeshCollider collider in initialColliders)
        {
            if ((collider.gameObject.layer == groundLayer || collider.gameObject.layer == foregroundLayer)  && collider.enabled && !collider.isTrigger)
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