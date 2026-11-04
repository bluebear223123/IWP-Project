using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Entities/EnemyStats")]
public class EnemyStats : ScriptableObject
{
    public string enemyName;

    public int maxhealth;
}
