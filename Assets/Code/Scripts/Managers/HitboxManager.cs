using UnityEngine;
using System.Globalization;

public enum HitboxTarget
{
    Player,
    Enemy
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

    public string HitboxAdditionalDataString(int damage, float stun)
    {
        string s = "";

        s += "DMG:" + damage.ToString();
        s += "|STUN:" + stun.ToString(CultureInfo.InvariantCulture);

        return s;
    }

    /// <summary>
    /// <b>ADDITIONAL DATA FORMAT (may be updated but old formats will be supported):</b><br></br>
    /// <i>Keep in mind that you can use <b>HitboxAdditionalDataString()</b> to generate this string instead of typing it out manually!</i>
    /// <br></br><br></br>
    /// DMG:[(int) damage]|STUN:[(float) stun]
    /// </summary>
    public BoxCollider SpawnBoxHitbox(HitboxTarget target, string additionalData, Vector3 position, Quaternion rotation, Vector3 size, float destroyAfter)
    {
        BoxCollider hitbox = Instantiate(boxHitboxPrefab).GetComponent<BoxCollider>();

        hitbox.transform.position = position;
        hitbox.transform.rotation = rotation;
        hitbox.size = size;

        hitbox.name = $"{target.ToString()}_{additionalData}";

        Destroy(hitbox.gameObject, destroyAfter);

        return hitbox;
    }
}
