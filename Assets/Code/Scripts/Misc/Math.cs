using UnityEngine;

public class Math : MonoBehaviour
{
    Global g;

    void Awake()
    {
        g = Global.Instance;
    }

    public bool IsPointInCollider(Vector2 point, Collider collider)
    {
        return collider.ClosestPoint(point) == (Vector3)point;
    }

    public bool IsObjectAtPoint(Vector2 point, LayerMask layer, string tag = "NONE")
    {
        Vector3 rayCastOrigin = new Vector3(point.x, point.y, -1f);
        Vector3 rayCastDirection = Vector3.forward;
        float rayCastLength = 2f;

        RaycastHit hit;

        if (Physics.Raycast(rayCastOrigin, rayCastDirection, out hit, rayCastLength, layer))
        {
            if (tag != "NONE")
                return hit.collider.CompareTag(tag);

            return true;
        }

        return false;
    }

    public bool IsPointInRect(Vector2 point, Rect rect)
    {
        return rect.Contains(point);
    }

    // (i did not make ts)
    public Vector2 GetCatmullRomPosition(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        //FIRST WE CAT
        // THEN WE MULL
        float t2 = t * t;
        float t3 = t2 * t;

        return 0.5f * (
            (2f * p1) +
            (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
            (-p0 + 3f * p1 - 3f * p2 + p3) * t3
        );
    }

    public Vector2 AToB(Vector2 a, Vector2 b)
    {
        return b - a;
    }

    public Vector2 MidPoint(Vector2 a, Vector2 b)
    {
        return (a + b) / 2f;
    }

    public Vector2 RandomDir()
    {
        return new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized;
    }

    public Vector2 ConvertZRotDegToDirection(float zRotation)
    {
        float rad = zRotation * Mathf.Deg2Rad;

        float x = Mathf.Cos(rad);
        float y = Mathf.Sin(rad);

        return new Vector2(x, y).normalized;
    }

    public int CapInteger(int val, int min, int max)
    {
        if (val < min)
            val = min;
        else if (val > max)
            val = max;

        return val;
    }

    public float CapFloat(float val, float min, float max)
    {
        if (val < min)
            val = min;
        else if (val > max)
            val = max;

        return val;
    }
}
