using UnityEngine;
using System.Collections;
using UnityEngine.VFX;
public class Weapon : MonoBehaviour
{
    public GameObject hurtBullet;
    public GameObject grappleBullet;
    public PlayerStateManager stateManager;
    public Material normalMaterial;
    public Material grappleMaterial;
    public float shootCooldown;
    private GameObject hurtBulletCopy = null;
    private GameObject grappleBulletCopy = null;

    [Header("Particle Effects")]
    public TrailRenderer weaponTrail;
    public Material trailNormalMaterial;
    public Material trailGrappleMaterial;
    public VisualEffect muzzleFlash;

    public Transform shootPoint;
    private Bullets bulletScript;
    private Bullets grappleScript;
    [SerializeField] private bool canShoot;
    [SerializeField] private bool canShootGrapple;
    private MeshRenderer meshRenderer;
    public bool grappleMode = false;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        canShoot = true;
        canShootGrapple = true;
    }

    // Update is called once per frame
    void Update()
    {
        

        //MATERIAL RENDER
        if(!stateManager.hookDisabled)
        {

            if (stateManager.inputHandler.CheckFireMode())
            {
                grappleMode = !grappleMode;

            }
            if (grappleMode)
            {
                meshRenderer.material = grappleMaterial;
                weaponTrail.material = trailGrappleMaterial;
            }
            else
            {
                meshRenderer.material = normalMaterial;
                weaponTrail.material = trailNormalMaterial; 
            }
        }
        

        if(grappleScript != null)
        {
            stateManager.canGrapple = grappleScript.HitValidTarget();
        }
        

        if (stateManager.aiming)
        {
            if (!grappleMode && canShoot)
            {
                if (stateManager.inputHandler.CheckAttack())
                {
                    Debug.Log("Fired");
                    StartCoroutine(ShootBullet());
                    muzzleFlash.Play();
                }
                    
            }
            else if (grappleMode && canShootGrapple)
            {
                if (stateManager.inputHandler.CheckAttack())
                {
                    Debug.Log("Fired");
                    StartCoroutine(ShootGrapple());
                }
            }
        }
    }

    private IEnumerator ShootBullet()
    {
        stateManager.playerAudio.PlayShoot();
        StartCoroutine(ShootCD());
        if (hurtBulletCopy != null) 
        {
            Destroy(hurtBulletCopy);
            hurtBulletCopy = null;
        }
        hurtBulletCopy = Instantiate(hurtBullet, stateManager.shootPoint.position, Quaternion.identity); //make bullet
        bulletScript = hurtBulletCopy.GetComponent<Bullets>();
        bulletScript.bulletDirection = (stateManager.aimTarget.position - shootPoint.position).normalized;
        //g.sound_manager.PlaySFX(SFX.GunShoot, false, 1f, 1f);
        yield return new WaitForSeconds(1f);
      
    }

    private IEnumerator ShootGrapple()
    {
        stateManager.playerAudio.PlayGrappleShoot();
        StartCoroutine(GrappleCD());
        if(grappleBulletCopy != null)
        {
            Destroy(grappleBulletCopy);
            grappleScript = null;
            grappleBulletCopy = null;
        }
        grappleBulletCopy = Instantiate(grappleBullet, shootPoint.position, Quaternion.identity);
        grappleScript = grappleBulletCopy.GetComponent<Bullets>();
        grappleScript.bulletDirection = (stateManager.aimTarget.position - shootPoint.position).normalized;
        grappleScript.isGrapple = true;
        yield return new WaitForSeconds(1f);
    }

    public void DestroyGrappleBullet()
    {
        if(grappleBulletCopy != null)
        {
            Destroy(grappleBulletCopy);
            grappleScript = null;
            grappleBulletCopy = null;
        }
    }
    private IEnumerator ShootCD()
    {
        canShoot= false;
        yield return new WaitForSeconds(shootCooldown);
        canShoot = true;
    }

    private IEnumerator GrappleCD()
    {
        canShootGrapple = false;
        yield return new WaitForSeconds(shootCooldown);
        canShootGrapple = true;
    }

    public void Reset()
    {
        StopAllCoroutines();
        canShoot = true;
        canShootGrapple = true;
    }
    public void Push()
    {
        if(hurtBulletCopy !=null)
        {
            stateManager.playerAudio.PlayPush();
            Vector3 knockbackDir = (stateManager.transform.position - hurtBulletCopy.transform.position).normalized;

            if (Vector3.Distance(stateManager.transform.position, hurtBulletCopy.transform.position) <= stateManager.stats.pushRadius)
            {
                stateManager.pushVelocity = new Vector3(knockbackDir.x, knockbackDir.y, 0f) * stateManager.stats.pushPower;
            }

            Destroy(hurtBulletCopy);
            hurtBulletCopy = null;
        }
    }
}
