using DG.Tweening;
using UnityEngine;

public class ThrowableBone : MonoBehaviour
{
    Global g;

    SpriteRenderer sr;
    BoxCollider triggerCollider;
    BoxCollider solidCollider;
    private bool inactive = false;

    void Awake()
    {
        g = Global.Instance;

        triggerCollider = GetComponent<BoxCollider>();
        solidCollider = transform.GetChild(0).GetComponent<BoxCollider>();

        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Physics.IgnoreCollision(solidCollider, g.player_stateManager.playerCollider);

        foreach (Enemy e in g.current_room.enemiesInRoom)
        {
            Physics.IgnoreCollision(solidCollider, e.solidCollider);
        }
    }

    void Update()
    {
        if (IsGrounded() && !inactive)
        {
            sr.DOFade(0f, 1f).SetEase(Ease.OutQuad);
            inactive = true;
            triggerCollider.enabled = false;

            Destroy(gameObject, 1f);
        }
    }

    private bool IsGrounded()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position - new Vector3(0, 0.5f), 0.5f, g.groundLayer);
        return hits.Length > 0;
    }
}
