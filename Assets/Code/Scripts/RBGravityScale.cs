using UnityEngine;

public class RBGravityScale : MonoBehaviour
{
    Rigidbody rb;

    public float gravityScale = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        rb.AddForce(Vector3.down * 9.82f * gravityScale, ForceMode.Acceleration);
    }
}
