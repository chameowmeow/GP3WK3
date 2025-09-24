using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Game game = new Game(); // Calls the Game script 
        
            game.AddEnemy(new Enemy(EnemyType.Range));
            game.AddEnemy(new Enemy(EnemyType.Tank));
            game.AddEnemy(new Enemy(EnemyType.Melee));
            game.AddEnemy(new Enemy(EnemyType.Magic));

            int totalHP = game.CalculateTotalHP();
            Debug.Log("TotalHP of enemy army: " + totalHP);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

//create empty, attach gamemanager script and run for debug