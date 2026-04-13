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
    }
}
