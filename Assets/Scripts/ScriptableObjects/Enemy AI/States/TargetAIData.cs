using System.Collections;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

[CreateAssetMenu(fileName = "TargetData", menuName = "Enemy AI/States/TargetAIData")]
public class TargetAIData : AIStateData
{
    public override void EnterState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Entering Wandering State");
    }

    public override void ExitState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Exiting Wandering State");
    }

    public override IEnumerator TakeTurn(EnemyAI enemy)
    {
        Enemy entity = enemy.GetEnemy();

        yield return entity.RandomMovement(enemy);
    }
}
