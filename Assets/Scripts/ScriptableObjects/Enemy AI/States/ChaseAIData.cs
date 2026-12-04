using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "ChaseAIData", menuName = "Enemy AI/States/ChaseAIData")]
public class ChaseAIData : AIStateData
{
    public override void EnterState(EnemyAI enemy)
    {
        Enemy e = enemy.GetEnemy();

        if (e == null) return;

        CharacterController target = e.GetCurrTarget();

        if (target == null) return;

        Debug.Log(enemy.name + " ,Entering Chase State, target: " + target);
    }

    public override void ExitState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Exiting Chase State");
    }

    public override IEnumerator TakeTurn(EnemyAI enemy)
    {
        Enemy e = enemy.GetEnemy();

        if (e == null) yield break;

        CharacterController target = e.GetCurrTarget();

        if (target == null) yield break;

        yield return e.MoveToTarget(enemy, target);
    }
}
