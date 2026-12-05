using System.Collections;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

[CreateAssetMenu(fileName = "TargetData", menuName = "Enemy AI/States/TargetAIData")]
public class TargetAIData : AIStateData
{
    public override void EnterState(EnemyAI enemy)
    {
        Enemy e = enemy.GetEnemy();

        if (e == null) return;

        CharacterController target = e.GetCurrTarget();

        if (target == null) return;

        Debug.Log(enemy.name + " ,Entering Targetting State, target: " + target);
    }

    public override void ExitState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Exiting Targetting State");
    }

    public override IEnumerator TakeTurn(EnemyAI enemy)
    {
        Enemy e = enemy.GetEnemy();

        if (e == null) yield break;

        //set the target again incase there was a switch in priority in this turn
        e.SetTarget(enemy.GetTarget());

        CharacterController target = e.GetCurrTarget();

        if (target == null) yield break;

        yield return e.MoveToTarget(enemy, target);
    }
}
