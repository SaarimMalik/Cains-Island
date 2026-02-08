using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField] private Transform _playerTransform;
    [SerializeField] private Vector3 _offset;

    private void Update()
    {
        transform.position = _playerTransform.position + _offset;
    }
}
