using UnityEngine;

public class Hazard : MonoBehaviour
{
    Global g;

    private float hurtCooldown = 0f;

    void Awake()
    {
        if (Global.initialized)
        {
            g = Global.Instance;
        }
        else
        {
            this.enabled = false;
            return;
        }
    }

    private void Update()
    {
        if (hurtCooldown > 0)
            hurtCooldown -= Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hurtCooldown > 0)
            return;

        if (other.CompareTag("Player"))
        {
            g.player_stateManager.DamagePlayer(20, Vector2.up);
            g.player.transform.position = g.path_finding.GroundNodeClosestToPoint(g.player.transform.position, 100f).position + new Vector2(0, 0.5f);

            hurtCooldown = 0.5f;
            return;
        }
    }
}
