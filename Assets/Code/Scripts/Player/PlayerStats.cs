using DG.Tweening;
using System.Collections;
using UnityEngine;

public class PlayerStatsOld : MonoBehaviour
{

    //private IEnumerator IFrameVisuals(float duration)
    //{
    //    float elapsedTime = 0f;

    //    bool lowOpacity = true;
    //    Tween opacityTween = null;

    //    g.player_movement.spriteRenderer.color = Color.red;

    //    yield return new WaitForSecondsRealtime(0.1f);

    //    g.player_movement.spriteRenderer.color = Color.white;

    //    while (elapsedTime < duration)
    //    {
    //        opacityTween.Kill();
    //        opacityTween = g.player_movement.spriteRenderer.DOFade(lowOpacity ? 0.05f : 0.5f, 0.1f);

    //        lowOpacity = !lowOpacity;

    //        yield return new WaitForSeconds(0.1f);
    //        elapsedTime += 0.1f;
    //    }

    //    opacityTween.Kill();

    //    g.player_movement.spriteRenderer.color = Color.white;
    //}

    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("Enemy"))
    //    {
    //        Vector2 damageDir = transform.position.x < other.transform.position.x ? Vector2.left : Vector2.right;

    //        if (g.player_shoot._isGrappling && g.player_shoot._grappleTargetTransform.GetComponent<Enemy>().ID == other.transform.GetComponent<Enemy>().ID)
    //        {
    //            g.player_shoot.EndGrapple();
    //            g.player_movement.rb3D.AddForce(((Vector3)damageDir + Vector3.up).normalized * 1500f);
    //            other.transform.GetComponent<Enemy>().Hurt(50);

    //            return;
    //        }

    //        DamagePlayer(20, damageDir);
    //    }
    //    else if (other.CompareTag("Bone"))
    //    {
    //        Vector2 damageDir = transform.position.x < other.transform.position.x ? Vector2.left : Vector2.right;

    //        DamagePlayer(20, damageDir);

    //        Destroy(other.gameObject);
    //    }
    //}

}
