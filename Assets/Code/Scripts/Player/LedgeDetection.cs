using UnityEngine;

public class LedgeDetection : MonoBehaviour
{

    Global g;
    [SerializeField] private float _radius;
    [SerializeField] private LayerMask _whatIsLedge;

    [SerializeField]private bool _canDetect = true;
    private void Start()
    {
        g = Global.Instance;
    }

    private void Update()
    {
        if(_canDetect)
        {
            g.player_movement.ledgeDetected = Physics.CheckSphere(transform.position, _radius, _whatIsLedge);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, _radius); 
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            _canDetect = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            _canDetect = true;
        }
    }
}
