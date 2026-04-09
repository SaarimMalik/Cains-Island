using UnityEngine;

public enum Particle
{
    E1_KickDirt,
    Alvar_TakeDamage,
    Alvar_LethalDamage,
    E1_TakeDamage,
    E1_LethalDamage
}

public class ParticleManager : MonoBehaviour
{
    Global g;

    [SerializeField] private Transform particleObject;
    public ParticleSystem[] particles;

    void Awake()
    {
        g = Global.Instance;

        particles = particleObject.GetComponentsInChildren<ParticleSystem>();
    }

    public ParticleSystem PlayParticleSystem(Particle particle, Vector2 position, Quaternion rotation)
    {
        ParticleSystem ps = Instantiate(particles[(int)particle]);
        Destroy(ps, ps.main.duration);

        ps.gameObject.transform.position = position;
        ps.gameObject.transform.rotation = rotation;

        ps.Play();

        return ps;
    }
}
