using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class CombatTracker : MonoBehaviour
{
    Global g;
    [SerializeField] private List<Enemy> enemiesInCombat = new List<Enemy>();

    private void Start()
    {
        g = Global.Instance;    
    }

    private void Update()
    {
        if(enemiesInCombat.Count > 0)
        {
            g.player_movement.inCombat = true;
        }
        else
        {
            g.player_movement.inCombat = false;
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
