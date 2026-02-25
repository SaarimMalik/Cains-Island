using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    Global g;

    [SerializeField] private float followSpeed = 0.1f;
    [SerializeField] private Vector3 offset;

    void Awake()
    {
        g = Global.Instance;
    }

    void LateUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, g.player.transform.position + offset, followSpeed);

        if (g.current_room != null)
        {
            CheckRoomEdges();
        }
    }

    private void CheckRoomEdges()
    {
        float distance = Mathf.Abs(g.cam.transform.position.z);

        float camHeight = 2f * distance * Mathf.Tan(g.cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float camWidth = camHeight * g.cam.aspect;

        float camHalfHeight = camHeight * 0.5f;
        float camHalfWidth = camWidth * 0.5f;

        Vector3 camPos = g.cam.transform.position;

        RoomCorner[] corners = g.current_room.roomCorners;

        bool touchedLeftRightEdge = false;
        bool touchedTopBottomEdge = false;

        // LEFT edges
        foreach (Vector2Int edge in g.current_room.leftEdges)
        {
            int i0 = edge.x;
            int i1 = edge.y;
            float yMin = Mathf.Min(corners[i0].pos.y, corners[i1].pos.y);
            float yMax = Mathf.Max(corners[i0].pos.y, corners[i1].pos.y);
            float edgeX = (corners[i0].pos.x + corners[i1].pos.x) * 0.5f; // vertical edge X (average if slightly off)

            if (camPos.y + camHalfHeight > yMin &&
                camPos.y - camHalfHeight < yMax &&
                camPos.x - camHalfWidth < edgeX)
            {
                camPos.x = edgeX + camHalfWidth;
                touchedLeftRightEdge = true;
                break;
            }
        }

        // RIGHT edges (only if no left edge applied)
        if (!touchedLeftRightEdge)
        {
            foreach (Vector2Int edge in g.current_room.rightEdges)
            {
                int i0 = edge.x;
                int i1 = edge.y;
                float yMin = Mathf.Min(corners[i0].pos.y, corners[i1].pos.y);
                float yMax = Mathf.Max(corners[i0].pos.y, corners[i1].pos.y);
                float edgeX = (corners[i0].pos.x + corners[i1].pos.x) * 0.5f;

                if (camPos.y + camHalfHeight > yMin &&
                    camPos.y - camHalfHeight < yMax &&
                    camPos.x + camHalfWidth > edgeX)
                {
                    camPos.x = edgeX - camHalfWidth;
                    touchedLeftRightEdge = true;
                    break;
                }
            }
        }

        // BOTTOM edges
        foreach (Vector2Int edge in g.current_room.bottomEdges)
        {
            int i0 = edge.x;
            int i1 = edge.y;
            float xMin = Mathf.Min(corners[i0].pos.x, corners[i1].pos.x);
            float xMax = Mathf.Max(corners[i0].pos.x, corners[i1].pos.x);
            float edgeY = (corners[i0].pos.y + corners[i1].pos.y) * 0.5f;

            if (camPos.x + camHalfWidth > xMin &&
                camPos.x - camHalfWidth < xMax &&
                camPos.y - camHalfHeight < edgeY)
            {
                camPos.y = edgeY + camHalfHeight;
                touchedTopBottomEdge = true;
                break;
            }
        }

        // TOP edges (only if no bottom edge applied)
        if (!touchedTopBottomEdge)
        {
            foreach (Vector2Int edge in g.current_room.topEdges)
            {
                int i0 = edge.x;
                int i1 = edge.y;
                float xMin = Mathf.Min(corners[i0].pos.x, corners[i1].pos.x);
                float xMax = Mathf.Max(corners[i0].pos.x, corners[i1].pos.x);
                float edgeY = (corners[i0].pos.y + corners[i1].pos.y) * 0.5f;

                if (camPos.x + camHalfWidth > xMin &&
                    camPos.x - camHalfWidth < xMax &&
                    camPos.y + camHalfHeight > edgeY)
                {
                    camPos.y = edgeY - camHalfHeight;
                    touchedTopBottomEdge = true;
                    break;
                }
            }
        }

        transform.position = camPos;
    }
}
