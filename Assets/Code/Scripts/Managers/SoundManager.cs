using DG.Tweening;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public enum Music
{
    TestTrack1,
    TestTrack2,
    MenuMusic,
    ExplorationMusic,
    ExplorationMusic2,
    CombatMusic1,
    Ambience1,
    Ambience2,
    BossMusic,
    TownMusic,
    FillFromCombat1,
    FillToCombat1,
    DialogueMusic,
    OutroMusic
}

public enum SFX
{
    TestSFX,
    ButtonHover,
    GunShoot,
    GrappleShoot,
    PullStart,
    PullLoop,
    PullEnd,
    Push,
    Dash,
    Footsteps,
    Attack1,
    Attck2,
    Attack3,
    ImpactWood,
    ImpactDirt,
    MeleeImpact,
    Jump,
    Wings,
    FlyingIdle,
    FlyingHit,
    FlyingHit2,
    FlyingAttack,
    GroundAttack,
    GroundHit,
    GroundDeath,
    WoodBreak,
    StoneBreak,
    Hitstun,
    TrollAttackLight,
    TrollAttackStrong,
    TrollRetreat,
    TrollScream,
    TrollIntro,
    Edith1_1,
    Edith1_2,
    Edith1_3,
    Edith2_1,
    Edith3_1_1,
    Edith3_2_1,
    Edith3_3_1,
    Edith3_3_2,
    Edith3_3_3,
    Edith3_3_4,
    Edith3_3_5,
    Edith3_3_6,
    Edith3_3_7,
    FallOffWall,
    Heal,
    CircleAppear,
    CircleDisappear,
    HealthPickup
}

[System.Serializable]
public class SoundEffect
{
    public SFX sfx;
    public AudioSource audioSource;
    public float baseVolume = 1f;

    public Vector2 location = Vector2.zero;
    public float playRange = 100f;
    public bool stopOnSceneUnload = true;
}

public class SoundManager : MonoBehaviour
{
    Global g;

    public float sfxVolume = 1f;
    public float musicVolume = 1f;

    [SerializeField] private Transform musicObject;
    public AudioSource[] musicTracks;

    [SerializeField] private Transform sfxObject;
    [SerializeField] private Transform sfxPoolObject;
    public AudioSource[] soundEffects;
    public SoundEffect[][] sfxPool;

    public AudioSource currentPlayingTrack;
    public float musicBaseVolume = 1f;

    private List<SoundEffect> pausedSFXs;

    void Awake()
    {
        g = Global.Instance;

        soundEffects = sfxObject.GetComponentsInChildren<AudioSource>();
        
        sfxPool = new SoundEffect[soundEffects.Length][];
        for (int i = 0; i < soundEffects.Length; i++)
        {
            sfxPool[i] = new SoundEffect[3];

            for (int j = 0; j < sfxPool[i].Length; j++)
            {
                AudioSource obj = Instantiate(soundEffects[i].gameObject, sfxPoolObject).GetComponent<AudioSource>();

                sfxPool[i][j] = new SoundEffect();
                sfxPool[i][j].audioSource = obj;
                sfxPool[i][j].sfx = (SFX)i;
            }
        }

        musicTracks = musicObject.GetComponentsInChildren<AudioSource>();

        pausedSFXs = new List<SoundEffect>();
    }

    void Update()
    {
        UpdateSFXs();
    }

    public void PlayMusic(Music music, float fadeTime, bool crossFade, float volume = 1f, float pitch = 1f, float fadeDelay = 0f, bool loop = true, bool startAtCurrentTrackTime = false)
    {
        AudioSource oldTrack = currentPlayingTrack;
        AudioSource newTrack = musicTracks[(int)music];

        if (oldTrack != null)
        {
            DOTween.To(() => oldTrack.volume, x =>
            {
                oldTrack.volume = x * musicVolume;
            }, 0f, fadeTime).OnComplete(() =>
            {
                oldTrack.Stop();
            }).SetDelay(fadeDelay);
        }

        newTrack.volume = 0;
        newTrack.pitch = pitch;
        newTrack.loop = loop;

        newTrack.Play();

        if (startAtCurrentTrackTime && oldTrack != null)
            newTrack.time = oldTrack.time;

        DOTween.To(() => newTrack.volume, x =>
        {
            newTrack.volume = x * musicVolume;
        }, volume, fadeTime).OnComplete(() =>
        {
            musicBaseVolume = volume;
            currentPlayingTrack = newTrack;
        }).SetDelay(crossFade ? fadeDelay : fadeTime);
    }

    public SoundEffect PlaySFX(SFX sfx, bool loop, float volume, float pitch, Vector2 location = default, float playRange = -1f, bool stopOnSceneUnload = true)
    {
        SoundEffect soundEffect = null;

        foreach (SoundEffect s in sfxPool[(int)sfx])
        {
            if (!s.audioSource.isPlaying)
            {
                soundEffect = s;
                break;
            }
        }

        if (soundEffect == null)
            soundEffect = sfxPool[(int)sfx][0];

        soundEffect.baseVolume = volume;
        soundEffect.audioSource.volume = volume * sfxVolume;
        soundEffect.location = location;
        soundEffect.playRange = playRange;
        soundEffect.audioSource.pitch = pitch;
        soundEffect.audioSource.loop = loop;
        soundEffect.stopOnSceneUnload = stopOnSceneUnload;

        soundEffect.audioSource.Play();

        return soundEffect;
    }

    public void StopAllSFXs()
    {
        for (int i = 0; i < sfxPool.Length; i++)
        {
            foreach (SoundEffect soundEffect in sfxPool[i])
            {
                if (soundEffect.audioSource.isPlaying && soundEffect.stopOnSceneUnload)
                {
                    soundEffect.audioSource.Stop();
                }   
            }
        }
    }

    public void PauseAllSFX(bool pause = true)
    {
        if (pause)
        {
            for (int i = 0; i < sfxPool.Length; i++)
            {
                foreach (SoundEffect soundEffect in sfxPool[i])
                {
                    if (soundEffect.audioSource.isPlaying)
                    {
                        soundEffect.audioSource.Pause();
                        pausedSFXs.Add(soundEffect);
                    }
                }
            }
        }
        else
        {
            foreach (SoundEffect soundEffect in pausedSFXs)
            {
                soundEffect.audioSource.Play();
            }

            pausedSFXs.Clear();
        }
    }

    public void PauseMusic(bool pause = true)
    {
        if (currentPlayingTrack == null)
            return;

        if (pause)
        {
            currentPlayingTrack.Pause();
        }
        else
        {
            currentPlayingTrack.Play();
        }
    }

    public void StopMusic(float fadeTime = 0f, float fadeDelay = 0f)
    {
        if (currentPlayingTrack != null)
            Debug.Log("IT IS TRUE");
        else
            Debug.Log("IT IS NOT TRUE");

        if (currentPlayingTrack == null)
            return;

        DOTween.To(() => currentPlayingTrack.volume, x =>
        {
            currentPlayingTrack.volume = x * musicVolume;
        }, 0f, fadeTime).OnComplete(() =>
        {
            currentPlayingTrack.Stop();
        }).SetDelay(fadeDelay);
    }

    private void UpdateSFXs()
    {
        Vector2 playerPos = g.player.transform.position;

        for (int i = 0; i < sfxPool.Length; i++)
        {
            foreach (SoundEffect soundEffect in sfxPool[i])
            {
                if (soundEffect.audioSource.isPlaying && soundEffect.playRange != -1f)
                {
                    float distance = Vector2.Distance(playerPos, soundEffect.location);

                    if (distance > soundEffect.playRange)
                    {
                        soundEffect.audioSource.volume = 0f;
                    }
                    else
                    {
                        float newVolume = 1f - (distance / soundEffect.playRange);

                        soundEffect.audioSource.volume = soundEffect.baseVolume * newVolume * sfxVolume;
                    }
                }
            }
        }
    }
}
