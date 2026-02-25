using UnityEngine;

public enum Corner
{
    None = -1,
    TopLeft,
    TopRight,
    BottomLeft,
    BottomRight
}

public class RoomCorner : MonoBehaviour
{
    public Corner cornerType;

    public Vector2 pos;

    private void Awake()
    {
        pos = transform.position;
    }
}
