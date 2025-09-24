using UnityEngine;

public class GAMEMANAGER_O : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         GAME_O game = new GAME_O(); // Calls the Game script 

        game.AddEnemy(new Tank());


            int totalHP = game.CalculateTotalHP();
            Debug.Log("TotalHP of enemy army: " + totalHP);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
