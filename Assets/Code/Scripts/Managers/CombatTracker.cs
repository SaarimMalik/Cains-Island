using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CombatTracker : MonoBehaviour
{
    Global g;
    

    public GameObject enemy2BonePrefab;
    public int enemyIDCounter = 0;

    [SerializeField] private LayerMask enemyLayerMask;

    bool playingCombatMusic = false;

    private void Start()
    {
        g = Global.Instance;
        
    }

    public void Reset()
    {
        playingCombatMusic = false;
        g.sound_manager.StopMusic();
    }

    private void Update()
    {
        if (DetectEnemies())
        {
            if(!playingCombatMusic)     //playing bg music, then transition to combat music
            {
                if(SceneManager.GetActiveScene().name == "BossArea")
                {
                    //g.sound_manager.PlayMusic(Music.BossMusic, 0.5f, true);
                }
                else
                {
                    playingCombatMusic = true;
                    StartCoroutine(StartCombatMusic());
                }  
            }
            
        }
        else if(!DetectEnemiesOuterRange())
        {
            if(playingCombatMusic)
            {
                playingCombatMusic = false;
                g.sound_manager.PlayMusic(g.current_room.roomAudio, 1f, true);
            }
        }
    }

    private IEnumerator StartCombatMusic()
    {
        g.sound_manager.PlayMusic(Music.FillToCombat1, 0.5f, true, 0.4f);
        yield return new WaitForSeconds(1.5f);
        g.sound_manager.PlayMusic(Music.CombatMusic1, 0.5f, true);
    }

    private IEnumerator StopCombatMusc()
    {
        Debug.Log("Starting Fill");
        g.sound_manager.PlayMusic(Music.FillFromCombat1, 0.5f, true, 0.5f);
        yield return new WaitForSeconds(1.5f);
        Debug.Log("Starting Room Audio");
        g.sound_manager.PlayMusic(g.current_room.roomAudio, 0.75f, true);
    }

    bool DetectEnemies()
    {
        Collider[] hits = Physics.OverlapSphere(g.player_stateManager.transform.position, 12f, enemyLayerMask);
        return hits.Length > 0;
    }

    bool DetectEnemiesOuterRange()
    {
        Collider[] hits = Physics.OverlapSphere(g.player_stateManager.transform.position, 20f, enemyLayerMask);
        return hits.Length > 0;
    }

    public void RegisterEnemy(Enemy enemy)
    {

    }

    public void UnregisterEnemy(Enemy enemy)
    {
    }
}
