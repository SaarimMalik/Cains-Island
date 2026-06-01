#if UNITY_EDITOR
using JetBrains.Rider.Unity.Editor;
using TreeEditor;
#endif
using System;
using System.Collections;

using Unity.VisualScripting;
using UnityEngine;

public class Destructible : MonoBehaviour
{
    [SerializeField] private GameObject m_destructiblePrefab;
    [SerializeField] private SFX m_breakSFX;
    [SerializeField] private Vector3 m_offset;
    private Rigidbody m_rigidBody;

    [SerializeField] private float m_volume;
    [SerializeField] private float m_pitch;

    public bool destroyOnContact;

    [Header("Explosion Force")]
    [SerializeField] private float m_explosionForce;
    [SerializeField] private float m_explosionRadius;

    [Header("Despawning")]
    [SerializeField] private float m_fadeSpeed;
    [SerializeField] private float m_destroyDelay;
    [SerializeField] private float m_SleepCheckDelay;



    private void Start()
    {
        m_rigidBody = GetComponent<Rigidbody>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            if(destroyOnContact)
            {
                DestroyObject();
                Global.Instance.sound_manager.PlaySFX(m_breakSFX, false, m_volume, m_pitch);
            }
            else if(Global.Instance.player_stateManager.justGrappled)
            {
                DestroyObject();
                Global.Instance.sound_manager.PlaySFX(m_breakSFX, false, m_volume, m_pitch);
            }
            
        }
    }

    public void DestroyObject()
    {
        if(m_rigidBody != null)
        {
            Destroy(m_rigidBody);

        }
        
        if(TryGetComponent<Collider> (out Collider collider))
        {
            collider.enabled = false;
        }

        if(TryGetComponent<Renderer>(out Renderer renderer))
        {
            renderer.enabled = false;
        }

        GameObject destroyedInstance = Instantiate(m_destructiblePrefab, transform.position + m_offset, transform.rotation);

        Rigidbody[] rigidbodies = destroyedInstance.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody rb in rigidbodies)
        {
            if(rb != null)
            {
                //inherit velocity from original object
                rb.linearVelocity = m_rigidBody.linearVelocity;
                rb.angularVelocity = m_rigidBody.angularVelocity;
            }

            if(!destroyOnContact)
            {
                rb.AddExplosionForce(m_explosionForce, transform.position - new Vector3(10f, transform.position.y, transform.position.z), m_explosionRadius);
            }
            else
            {
                rb.AddExplosionForce(m_explosionForce, transform.position, m_explosionRadius);
            }
            
        }

        StartCoroutine(FadeOutRB(rigidbodies));
    }

    //some bullshit
    private IEnumerator FadeOutRB(Rigidbody[] rigidbodies)
    {
        WaitForSeconds wait = new WaitForSeconds(m_SleepCheckDelay);
        int activeRBs = rigidbodies.Length;

        while (activeRBs > 0)
        {
            yield return wait;

            foreach(Rigidbody rb in rigidbodies)
            {
                if(rb.IsSleeping())
                {
                    activeRBs--;
                }
            }
            
        }

        yield return new WaitForSeconds(m_destroyDelay);

        float time = 0;
        Renderer[] renderers = Array.ConvertAll(rigidbodies, GetRendererFromRigibody);

        foreach(Rigidbody rb in rigidbodies)
        {
            Destroy(rb.GetComponent<Collider>());
            Destroy(rb);
        }

        while (time < 1)
        {
            float step = Time.deltaTime * m_fadeSpeed;
            foreach(Renderer renderer in renderers)
            {
                renderer.transform.Translate(Vector3.down * (step / renderer.bounds.size.y), Space.World);
            }

            time += step;
            yield return null;
        }
        
        foreach(Renderer renderer in renderers)
        {
            Destroy(renderer.gameObject);
        }

        gameObject.SetActive(false);
    }

    private Renderer GetRendererFromRigibody(Rigidbody rb)
    {
        return rb.GetComponent<Renderer>();
    } 
}
