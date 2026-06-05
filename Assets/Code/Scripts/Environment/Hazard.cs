using DG.Tweening;
using System.Collections;
using UnityEngine;

public class Hazard : MonoBehaviour
{
    Global g;

    private float hurtCooldown = 0f;
    public int damage;
    private Vector3 damageDir;

    [SerializeField] private Transform respawnPoint;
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

        //g.player_stateManager.rb.linearVelocity += damageDir * 7.5f;
        g.ui_manager.blackFadeImage.DOFade(1f, 0.5f);


        g.player_stateManager.inputHandler.inputDisabled = true;
        g.player.gameObject.SetActive(false);
        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        yield return new WaitForSeconds(0.5f);

        g.player_stateManager.rb.linearVelocity = Vector3.zero;

        g.ui_manager.blackFadeImage.DOFade(0f, 0.5f);
        g.player.transform.position = respawnPoint.position;
        g.player.gameObject.SetActive(true);
        g.player_stateManager.UnfreezePlayer();
        g.player_stateManager.SwitchState(g.player_stateManager.idleState);
        g.player_stateManager.weapon.Reset();
        yield return new WaitForSeconds(0.5f);

        StartCoroutine(delay());
    }

    private IEnumerator delay()
    {
        yield return new WaitForSeconds(1f);
        g.player_stateManager.inputHandler.inputDisabled = false;
    }
}
