using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{
    Global g;

    void Awake()
    {
        g = Global.Instance;
    }

    void Update()
    {
        
    }

    public FoundPath FindPathToPoint(Vector2 point, Vector2 currentPos, bool enemyAirBorne, float maxNodeDistance, int maxIterations, float height)
    {
        FoundPath path = new FoundPath();
        path.pathNodes = new List<PathNode>();

        PathNode startNode = null;
        PathNode endNode = null;

        if (enemyAirBorne)
        {
            startNode = AirNodeClosestToPoint(currentPos, 10000f);
            endNode = AirNodeClosestToPoint(point, 10000f);
        }
        else
        {
            startNode = GroundNodeClosestToPoint(currentPos - new Vector2(0, height / 2f), 10000f);
            endNode = GroundNodeClosestToPoint(point, 10000f);
        }

        if (startNode == null || endNode == null)
        {
            return null;
        }

        PathNode currentPathNode = startNode;

        path.pathNodes.Add(currentPathNode);

        int iterations = 0;
        while (currentPathNode != null && iterations < maxIterations)
        {
            if (enemyAirBorne)
            {
                float lowestDistance = 1000f;
                int closestIndex = 0;

                Vector2 dir = g.math.AToB(currentPathNode.position, point).normalized;
                Vector2 targetPoint = currentPathNode.position + dir * 100f;

                for (int i = 0; i < currentPathNode.airNodeNeighbors.Length; i++)
                {
                    if (currentPathNode.airNodeNeighbors[i] == endNode)
                    {
                        closestIndex = i;
                        break;
                    }

                    float dist = Vector2.Distance(targetPoint, currentPathNode.airNodeNeighbors[i].position);

                    if (dist < lowestDistance)
                    {
                        lowestDistance = dist;
                        closestIndex = i;
                    }
                }

                currentPathNode = currentPathNode.airNodeNeighbors[closestIndex];
            }
            else
            {
                currentPathNode = GroundNodeClosestToPoint(currentPathNode.position + g.math.AToB(currentPathNode.position, endNode.position).normalized, maxNodeDistance, path.pathNodes.ToArray());
            }

            if (currentPathNode == endNode)
            {
                path.pathNodes.Add(currentPathNode);
                path.foundTarget = true;

                break;
            }

            if (currentPathNode == null)
                break;

            if (currentPathNode != startNode)
                path.pathNodes.Add(currentPathNode);

            iterations++;
        }

        return path;
    }

    public PathNode GroundNodeClosestToPoint(Vector2 point, float maxDistance, PathNode[] nodesToExclude = null)
    {
        float closestDistance = maxDistance;
        int closestIndex = -1;
        Vector3 p = (Vector3)point;

        for (int i = 0; i < g.current_room.groundNodes.Length; i++)
        {
            PathNode node = g.current_room.groundNodes[i];

            if (nodesToExclude != null)
            {
                if (nodesToExclude.Contains(node))
                    continue;
            }

            float distance = Vector3.Distance(p, node.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        if (closestIndex != -1)
            return g.current_room.groundNodes[closestIndex];
        else
            return null;
    }

    public PathNode AirNodeClosestToPoint(Vector2 point, float maxDistance, PathNode[] nodesToExclude = null)
    {
        float closestDistance = maxDistance;
        int closestIndex = -1;
        Vector3 p = (Vector3)point;

        for (int i = 0; i < g.current_room.airNodes.Length; i++)
        {
            PathNode node = g.current_room.airNodes[i];

            if (nodesToExclude != null)
            {
                if (nodesToExclude.Contains(node))
                    continue;
            }

            float distance = Vector3.Distance(p, node.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestIndex = i;
            }
        }

        if (closestIndex != -1)
            return g.current_room.airNodes[closestIndex];
        else
            return null;
    }
}

public class PathNode
{
    public Vector2 position;
    public bool airNode;

    public bool active = true;
    public PathNode[] airNodeNeighbors;
}

public class FoundPath
{
    public List<PathNode> pathNodes;

    public bool foundTarget = false;
}
