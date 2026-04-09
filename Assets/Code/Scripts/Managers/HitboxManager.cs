using UnityEngine;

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

    // ADDITIONAL DATA FORMAT:
    //
    // DMG:[damage]|STUN:[stun]

    public BoxCollider SpawnBoxHitbox(HitboxTarget target, string additionalData, Vector3 position, Quaternion rotation, Vector3 size, float destroyAfter)
    {
        BoxCollider hitbox = Instantiate(boxHitboxPrefab).GetComponent<BoxCollider>();

        hitbox.transform.position = position;
        hitbox.transform.rotation = rotation;
        hitbox.size = size;

        hitbox.name = $"{target.ToString()}:{additionalData}";

        Destroy(hitbox.gameObject, destroyAfter);

        return hitbox;
    }
}
