using DG.Tweening;
using System.Collections;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    Global g;

    public int hp = 100;
    public float stunTimer = 0f;
    public float speed = 10f;

    public float iFrames = 0;

    private Coroutine iFrameVisualsRoutine;

    void Awake()
    {
        g = Global.Instance;

        
    }

    void Update()
    {
        if (iFrames > 0)
            iFrames -= Time.deltaTime;

        if (stunTimer > 0f)
            stunTimer -= Time.deltaTime;

        g.ui_manager.playerHPSlider.value = hp;
    }

    public void DamagePlayer(int damage, Vector2 damageDirection)
    {
        if (iFrames > 0)
            return;

        hp -= damage;
        iFrames = 1f;


        if (hp <= 0)
        {
            g.game_manager.hitStun += 0.2f;

            hp = 0;
            KillPlayer();
        }
        else
        {
            g.game_manager.hitStun += 0.1f;

            g.player_movement.rb3D.AddForce((Vector3)(damageDirection + Vector2.up).normalized * 750f);

            g.particle_manager.PlayParticleSystem(Particle.Alvar_TakeDamage, transform.position, transform.rotation);

            if (iFrameVisualsRoutine != null)
                StopCoroutine(iFrameVisualsRoutine);

            iFrameVisualsRoutine = StartCoroutine(IFrameVisuals(iFrames));
        }
    }

    public void HealPlayer(int health)
    {
        hp = g.math.CapInteger(hp + health, 0, 100);
    }

    private IEnumerator IFrameVisuals(float duration)
    {
        float elapsedTime = 0f;

        bool lowOpacity = true;
        Tween opacityTween = null;

        g.player_movement.spriteRenderer.color = Color.red;

        yield return new WaitForSecondsRealtime(0.1f);

        g.player_movement.spriteRenderer.color = Color.white;

        while (elapsedTime < duration)
        {
            opacityTween.Kill();
            opacityTween = g.player_movement.spriteRenderer.DOFade(lowOpacity ? 0.05f : 0.5f, 0.1f);

            lowOpacity = !lowOpacity;

            yield return new WaitForSeconds(0.1f);
            elapsedTime += 0.1f;
        }

        opacityTween.Kill();

        g.player_movement.spriteRenderer.color = Color.white;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Vector2 damageDir = transform.position.x < other.transform.position.x ? Vector2.left : Vector2.right;

            if (g.player_shoot._isGrappling && g.player_shoot._grappleTargetTransform.GetComponent<Enemy>().ID == other.transform.GetComponent<Enemy>().ID)
            {
                g.player_shoot.EndGrapple();
                g.player_movement.rb3D.AddForce(((Vector3)damageDir + Vector3.up).normalized * 1500f);
                other.transform.GetComponent<Enemy>().Hurt(50);

                return;
            }

            DamagePlayer(20, damageDir);
        }
        else if (other.CompareTag("Bone"))
        {
            Vector2 damageDir = transform.position.x < other.transform.position.x ? Vector2.left : Vector2.right;

            DamagePlayer(20, damageDir);

            Destroy(other.gameObject);
        }
    }

    public void KillPlayer()
    {
        g.particle_manager.PlayParticleSystem(Particle.Alvar_LethalDamage, transform.position, transform.rotation);

        if (g.immortal)
            return;

        g.ui_manager.playerHPSlider.value = 0;

        gameObject.SetActive(false);
        g.player_movement.rb3D.isKinematic = true;
    }
}
