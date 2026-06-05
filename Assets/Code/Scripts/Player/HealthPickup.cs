using UnityEngine;
using UnityEngine.Events;

public class HealthPickup : MonoBehaviour
{
    Global g;

    public float topSpeed = 5f;
    private float speed = 0f;

    public Vector2 initialDirection;

    private float spawnTime;
    private const float reachThreshold = 0.3f;

    public float decelDuration = 0.15f;
    public float accelDuration = 0.35f;

    private float reachTimer = 0.5f;

    void Awake()
    {
        g = Global.Instance;

        spawnTime = Time.time;
    }

    void Update()
    {
        float elapsed = Time.time - spawnTime;

        if (elapsed < decelDuration)
        {
            float t = elapsed / decelDuration;
            speed = Mathf.Lerp(topSpeed, topSpeed * 0.5f, t);
        }
        else
        {
            float t = Mathf.Clamp((elapsed - decelDuration) / accelDuration, 0f, 1f);
            speed = Mathf.Lerp(topSpeed * 0.5f, topSpeed, t);
        }

        Vector2 target = g.player_stateManager.weapon.transformHandle.position;

        Vector2 toTarget = g.math.AToB(transform.position, target).normalized;
        Vector2 blendedDir = Vector2.Lerp(initialDirection.normalized, toTarget.normalized, Mathf.Clamp(elapsed / accelDuration, 0f, 1f)).normalized;

        transform.position += (Vector3)(blendedDir * speed * Time.deltaTime);

        if (g.math.AToB(transform.position, target).magnitude <= reachThreshold)
        {
            reachTimer -= Time.deltaTime;

            if (reachTimer <= 0)
            {
                g.player_stateManager.FillHealBar(4);

                Destroy(gameObject);
            }
        }
    }
}
