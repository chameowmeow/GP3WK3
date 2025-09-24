using System.Collections.Generic;
using UnityEngine;

public class GAME_O : MonoBehaviour
{
    private List<ENEMY_O> enemies = new List<ENEMY_O>(); // Creates a private list of enemies

    public void AddEnemy(ENEMY_O enemy)
    {
        enemies.Add(enemy);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int CalculateTotalHP()
    {
        int totalHP = 0;
        foreach (var enemy in enemies)
        {
            totalHP += enemy.CalculateEnemyHP(); // Communicates from our Game to our Enemy Script
        }

        return totalHP;
    }

    



}
