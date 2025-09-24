using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    public List<Enemy> enemies = new();

    public void AddEnemy(Enemy enemy)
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

