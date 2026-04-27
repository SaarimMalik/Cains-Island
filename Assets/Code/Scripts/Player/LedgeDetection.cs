using UnityEngine;
using DG.Tweening;
using UnityEditor;
public class LedgeDetection : MonoBehaviour
{

    Global g;
    [SerializeField] private float _radius;
    [SerializeField] private LayerMask _whatIsLedge;
    

    //[SerializeField]private bool _canDetect = true;
    private void Start()
    {
        g = Global.Instance;
    }


    private void Update()
    {
        
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, _radius);
    }

    

}
