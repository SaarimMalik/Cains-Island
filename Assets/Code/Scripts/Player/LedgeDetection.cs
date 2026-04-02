using UnityEngine;
using DG.Tweening;
using UnityEditor;
public class LedgeDetection : MonoBehaviour
{

    Global g;
    [SerializeField] private float _radius;
    [SerializeField] private LayerMask _whatIsLedge;
    private int _detectionFrames = 0;
    private const int _requiredFrames = 3;

    //[SerializeField]private bool _canDetect = true;
    private void Start()
    {
        g = Global.Instance;
    }


    private void Update()
    {
        bool sphereHit = Physics.CheckSphere(transform.position, _radius, _whatIsLedge);
        bool boxBlocked = IsUpperAreaBlocked();
        bool isFalling = g.player_movement.rb3D.linearVelocity.y < 0.1f;
        bool validDetection = sphereHit && (!boxBlocked || isFalling);
        if (validDetection)
            _detectionFrames++;
        else
            _detectionFrames = 0;
        int required = isFalling ? 1 : _requiredFrames;
        g.player_movement.ledgeDetected = _detectionFrames >= required;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, _radius);
    }

    private bool IsUpperAreaBlocked()
    {
        
        Collider box = GetComponent<BoxCollider>(); 
        return Physics.CheckBox(
            box.bounds.center,
            box.bounds.extents,
            transform.rotation,
            _whatIsLedge
        );
    }

}
