using UnityEngine;
using System.Globalization;

public class CustomHitbox : MonoBehaviour
{
    Global g;

    public HitboxTarget target;
    public int damage;
    public float stun;
    public bool inactivateAfterFirstHit;
    public Vector2 damageDirection;

    public Transform followPoint;
    private Vector3 positionOffset;
    private Quaternion rotationOffset;

    public bool hasParent = false;

    public bool inactive = false;

    void Awake()
    {
        g = Global.Instance;
    }

    private void Update()
    {
        if (followPoint != null)
        {
            transform.position = followPoint.position + followPoint.rotation * positionOffset;
            transform.rotation = followPoint.rotation * rotationOffset;
        }

        if (hasParent && followPoint == null)
        {
            Destroy(gameObject);
        }
    }

    public void Init()
    {
        string[] splitByUnderscore = gameObject.name.Split('_');
        string targetStr = splitByUnderscore[0];

        target = GetTargetFromString(targetStr);

        string additionalDataStr = splitByUnderscore[1];
        string[] splitByBracket = additionalDataStr.Split('|');
        
        string damageStr = splitByBracket[0].Split(':')[1];
        string stunStr = splitByBracket[1].Split(":")[1];
        string inactivateAfterFirstHitStr = splitByBracket[2].Split(":")[1];
        string damageDirectionStr = splitByBracket[3].Split(":")[1];

        damage = int.Parse(damageStr, CultureInfo.InvariantCulture);
        stun = float.Parse(stunStr, CultureInfo.InvariantCulture);
        inactivateAfterFirstHit = inactivateAfterFirstHitStr == "true";
        damageDirection = new Vector2(float.Parse(damageDirectionStr.Split(';')[0], CultureInfo.InvariantCulture), float.Parse(damageDirectionStr.Split(';')[1], CultureInfo.InvariantCulture));

        if (followPoint != null)
        {
            positionOffset = transform.position - followPoint.position;
            rotationOffset = Quaternion.Inverse(followPoint.rotation) * transform.rotation;
        }
    }

    private HitboxTarget GetTargetFromString(string str)
    {
        int max = (int)HitboxTarget.ENUM_MAX_VALUE;

        for (int i = 0; i < max; i++)
        {
            if (str == ((HitboxTarget)i).ToString())
            {
                return (HitboxTarget)i;
            }
        }

        return HitboxTarget.ENUM_MAX_VALUE;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (inactive)
            return;

        if (other.CompareTag("Player") && target == HitboxTarget.Player)
        {
            g.player_stateManager.DamagePlayer(damage, damageDirection);
            //g.player_stateManager.stunTimer = g.player_stateManager.stats.stunnnedTime;
            g.player_stateManager.hitStunned = true;

            if (inactivateAfterFirstHit)
                inactive = true;
        }
        else if (other.CompareTag("Enemy") && target == HitboxTarget.Enemy)
        {
            Enemy enemy = other.GetComponent<Enemy>();
            enemy.Hurt(damage);
            g.sound_manager.PlaySFX(SFX.MeleeImpact, false, 1f, 1f);
            g.camShaker.GenerateImpulse();
            g.player_stateManager.lastAttackHit = true;
            if (inactivateAfterFirstHit)
                inactive = true;
        }
    }
}
