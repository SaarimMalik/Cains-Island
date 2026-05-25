using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Hazard : MonoBehaviour
{
    Global g;

    private float hurtCooldown = 0f;
    public int damage;
    private Vector3 damageDir;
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
            damageDir = g.math.AToB(transform.position, other.transform.position).normalized;
            StartCoroutine(Respawn());

            hurtCooldown = 1f;
            return;
        }
    }

    private IEnumerator Respawn()
    {
        g.player_stateManager.DamagePlayer(damage, Vector2.left);

        g.player_stateManager.rb.linearVelocity += damageDir * 7.5f;
        //g.ui_manager.blackFadeImage.DOFade(1f, 0.5f);

        //g.player_stateManager.inputHandler.inputDisabled = true;
        //g.player_stateManager.rb.linearVelocity = Vector3.zero;

        //yield return new WaitForSeconds(0.5f);

        //g.player_stateManager.rb.linearVelocity = Vector3.zero;

        //g.ui_manager.blackFadeImage.DOFade(0f, 0.5f);
        //g.player.transform.position = g.path_finding.GroundNodeClosestToPoint(g.player.transform.position, 100f).position + new Vector2(0, 1.3f / 2f);

        yield return new WaitForSeconds(0.5f);

        g.player_stateManager.inputHandler.inputDisabled = false;
    }
}
