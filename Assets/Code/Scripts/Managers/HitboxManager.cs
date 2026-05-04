using UnityEngine;
using System.Globalization;

public enum HitboxTarget
{
    Player,
    Enemy,
    ENUM_MAX_VALUE
}

public class HitboxManager : MonoBehaviour
{
    Global g;

    [SerializeField] private GameObject boxHitboxPrefab;

    void Awake()
    {
        g = Global.Instance;
    }

    void Update()
    {

    }

    public string HitboxAdditionalDataString(int damage, float stun, bool inactivateAfterFirstHit, Vector2 damageDirection)
    {
        string s = "";

        s += "DMG:" + damage.ToString(CultureInfo.InvariantCulture);
        s += "|STUN:" + stun.ToString(CultureInfo.InvariantCulture);
        s += "|IAFH:" + inactivateAfterFirstHit.ToString(CultureInfo.InvariantCulture);
        s += "|DMGDIR:" + damageDirection.x.ToString(CultureInfo.InvariantCulture) + ";" + damageDirection.y.ToString(CultureInfo.InvariantCulture);

        return s;
    }

    /// <summary>
    /// <b>ADDITIONAL DATA FORMAT (may be updated but old formats will be supported):</b><br></br>
    /// <i>Keep in mind that you should use <b>HitboxAdditionalDataString()</b> to generate this string instead of typing it out manually!</i>
    /// <br></br><br></br>
    /// DMG:[(int) damage]|STUN:[(float) stun]|IAFH:[(bool) inactivate after first hit]|DMGDIR:[(Vector2) damage direction)]
    /// </summary>
    public BoxCollider SpawnBoxHitbox(HitboxTarget target, string additionalData, Vector3 position, Quaternion rotation, Vector3 size, float destroyAfter, GameObject parent = null, bool debugDraw = false)
    {
        BoxCollider hitbox = Instantiate(boxHitboxPrefab).GetComponent<BoxCollider>();

        if (parent != null)
        {
            hitbox.GetComponent<CustomHitbox>().followPoint = parent.transform;
            hitbox.GetComponent<CustomHitbox>().hasParent = true;
        }

        hitbox.transform.position = position;
        hitbox.transform.rotation = rotation;
        hitbox.transform.localScale = size;

        hitbox.name = $"{target.ToString()}_{additionalData}";
        hitbox.GetComponent<CustomHitbox>().Init();

        if (destroyAfter != -1f)
            Destroy(hitbox.gameObject, destroyAfter);

        if (debugDraw)
            hitbox.transform.GetComponent<SpriteRenderer>().enabled = true;

        return hitbox;
    }
}
