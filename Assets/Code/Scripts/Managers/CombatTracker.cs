using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CombatTracker : MonoBehaviour
{
    Global g;
    [SerializeField] private List<Enemy> enemiesInCombat = new List<Enemy>();
    bool playingCombatMusic = false;

    public GameObject enemy2BonePrefab;
    public int enemyIDCounter = 0;

    private void Start()
    {
        g = Global.Instance;
        
    }

    public void Reset()
    {
        enemiesInCombat.Clear();
    }

    private void Update()
    {

        if (enemiesInCombat.Count > 0)
        {
            
            if(!playingCombatMusic)
            {
                if(SceneManager.GetActiveScene().name == "BossArea")
                {
                    g.sound_manager.PlayMusic(Music.BossMusic, 1f, true);
                    playingCombatMusic = true;
                }
                else
                {
                    g.sound_manager.PlayMusic(Music.CombatMusic1, 1f, true);
                    playingCombatMusic = true;
                }
            }
        }
        else
        {
            
            if(playingCombatMusic)
            {
                g.sound_manager.PlayMusic(g.current_room.roomAudio, 1f, true);
                playingCombatMusic = false;
            }
        }
    }

    public void RegisterEnemy(Enemy enemy)
    {
        enemiesInCombat.Add(enemy);
        //Debug.Log("Registered Enemy: " + enemy.name);
    }

    public void UnregisterEnemy(Enemy enemy)
    {
        enemiesInCombat.Remove(enemy);
    }
}
