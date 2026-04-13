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

    private void Start()
    {
        g = Global.Instance;
        if(SceneManager.GetActiveScene().name != "TestLevel")
        {
            g.sound_manager.PlayMusic(Music.CombatMusic1, 1f, true);
        }
    }

    

    private void Update()
    {

        if (enemiesInCombat.Count > 0)
        {
            g.player_movement.inCombat = true;
            if(!playingCombatMusic)
            {
                    g.sound_manager.PlayMusic(Music.CombatMusic2, 1f, true);
                    playingCombatMusic = true;
            }
        }
        else
        {
            g.player_movement.inCombat = false;
            if(playingCombatMusic)
            {
                g.sound_manager.PlayMusic(Music.CombatMusic1, 1f, true);
                playingCombatMusic = false;
            }
        }
    }

    public void RegisterEnemy(Enemy enemy)
    {
        enemiesInCombat.Add(enemy);
        Debug.Log("Registered Enemy: " + enemy.name);
    }

    public void UnregisterEnemy(Enemy enemy)
    {
        enemiesInCombat.Remove(enemy);
    }
}
