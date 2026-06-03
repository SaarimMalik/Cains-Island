using UnityEngine;

public enum Particle
{
    E1_KickDirt,
    Alvar_TakeDamage,
    Alvar_LethalDamage,
    Alvar_Slash,
    E1_TakeDamage,
    E1_TD_1,
    E1_TD_2,
    E1_LethalDamage,
    E1_LD_1,
    E1_LD_2,
    Troll_SpawnLand,
    Troll_SlamLand,
    Troll_SlamAttack,
    Troll_JumpOffGround,
    Troll_StoneWither,
    Troll_SmokeWither,
    Troll_LightUp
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

    public ParticleSystem PlayParticleSystem(Particle particle, Vector3 position, Quaternion rotation)
    {
        ParticleSystem ps = Instantiate(particles[(int)particle]);
        Destroy(ps, ps.main.duration);

        ps.gameObject.transform.position = position;
        ps.gameObject.transform.rotation = rotation;

        ps.Play();

        return ps;
    }
}
