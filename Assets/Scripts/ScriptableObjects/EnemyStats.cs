using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Entities/EnemyStats")]
public class EnemyStats : ScriptableObject
{
    //for setting up enemy stats for different kinds of enemies in the game
    public string enemyName;

    //enemy stats
    [Header("Enemy Stats")]
    public int maxhealth;
    public int speed;
    public int totalActionPoints;

}
