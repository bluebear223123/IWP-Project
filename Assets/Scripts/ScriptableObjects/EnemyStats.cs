using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStats", menuName = "Entities/EnemyStats")]
public class EnemyStats : EntityStats
{
    //child of the entity class for enemy AI
    [Header("Enemy AI Settings")]
    [Range(0f, 1f)] public float RetreatThreashold = 0.1f; //for retreating the enemy at what hp %


    [Header("Enemy AI")]
    public List<AIStateData> AvailableStates;
    public AIStateData StartingState;
}
