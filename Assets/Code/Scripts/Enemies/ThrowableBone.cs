using DG.Tweening;
using UnityEngine;

public class ThrowableBone : MonoBehaviour
{
    Global g;

    SpriteRenderer sr;
    Collider triggerCollider;
    Collider solidCollider;
    private bool inactive = false;

    void Awake()
    {
        g = Global.Instance;

        triggerCollider = GetComponent<Collider>();
        solidCollider = transform.GetChild(0).GetComponent<Collider>();

        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Physics.IgnoreCollision(solidCollider, g.player_stateManager.playerCollider);

        foreach (Enemy e in g.current_room.enemiesInRoom)
        {
            if (e == null)
                continue;

            Physics.IgnoreCollision(solidCollider, e.solidCollider);
            Physics.IgnoreCollision(solidCollider, e.playerBlocker);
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
        Collider[] hitsGround = Physics.OverlapSphere(transform.position - new Vector3(0, 0.5f), 0.5f, g.groundLayer);
        Collider[] hitsForeground = Physics.OverlapSphere(transform.position - new Vector3(0, 0.5f), 0.5f, g.foregroundLayer);
        return hitsGround.Length > 0 || hitsForeground.Length > 0;
    }
}
