using Unity.Collections;
using UnityEngine;

public enum EnemyType // Lists the types of Enemies
{
    Range,
    Melee,
    Magic,
    Tank
}
public class Enemy : MonoBehaviour
{
    public EnemyType enemyType;

    public Enemy(EnemyType type)
    {
        this.enemyType = type; // saves the type so we can use it later
    }


    public int CalculateEnemyHP() // Using Switch Case, Sets the HP per enemy class
    {
        switch (enemyType)
        {
            case EnemyType.Melee:
                return 10;

            case EnemyType.Range:
                return 5;

            case EnemyType.Tank:
                return 20;

            case EnemyType.Magic:
                return 8;

            default:
                return 0;

        }
    }
}
