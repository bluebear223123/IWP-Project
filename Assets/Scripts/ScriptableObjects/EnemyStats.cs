using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Entities/EnemyStats")]
public class EnemyStats : EntityStats
{
    //child of the entity class
    [Header("Enemy AI")]
    public List<AIStateData> AvailableStates;
    public AIStateData StartingState;
}
