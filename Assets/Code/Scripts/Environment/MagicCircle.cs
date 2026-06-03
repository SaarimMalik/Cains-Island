using DG.Tweening;
using System.Collections;
using UnityEngine;

public class MagicCircle : MonoBehaviour
{
    [SerializeField] private GameObject magicCircle;
    [SerializeField] private ParticleSystem sparkEffects;
    [SerializeField] private float spawnRate;
    [SerializeField] private float deSpawnRate;

    [Header("Settings")]
    [SerializeField] private float sparkMaxRadius;
    [SerializeField] private float circleMaxSize;

    ParticleSystem.ShapeModule shape;

    //public bool expandSparks = false;
    //public bool allahuakbar = false;
    //public bool despawn = false;
    void Start()
    {
        shape = sparkEffects.shape;

        shape.radius = 0f;
        magicCircle.transform.localScale = Vector3.zero;
        sparkEffects.gameObject.SetActive(false);
    }

    public void SpawnCircle(bool soundOn)
    {
        //expandSparks = true;

        if(soundOn)
            Global.Instance.sound_manager.PlaySFX(SFX.CircleAppear, false, 1f, 1f);

        sparkEffects.gameObject.SetActive(true);
        DOTween.To(() => shape.radius, x => shape.radius = x, sparkMaxRadius, spawnRate);
        magicCircle.transform.DOScale(circleMaxSize, spawnRate);
    }


    public void DespawnCircle(bool playSound)
    {
        //expandSparks = true;

        if (playSound)
            Global.Instance.sound_manager.PlaySFX(SFX.CircleDisappear, false, 1f, 1f);

        DOTween.To(() => shape.radius, x => shape.radius = x, 0.0001f, deSpawnRate).OnComplete(() => { sparkEffects.gameObject.SetActive(false); });
        magicCircle.transform.DOScale(0f, deSpawnRate);
        
    }
    

    //// Update is called once per frame
    //void Update()
    //{
    //    if(allahuakbar)
    //    {
    //        if(!expandSparks)
    //        {
    //            if(despawn)
    //            {
    //                DespawnCircle();
    //            }
    //            else
    //            {
    //                SpawnCircle();
    //            }
                
    //        }
    //    }
    //}
}
