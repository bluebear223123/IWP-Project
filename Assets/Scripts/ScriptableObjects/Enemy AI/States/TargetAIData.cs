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

        CharacterController ptarget = e.GetCurrTarget();

        e.SetTarget(enemy.GetTarget());

        CharacterController target = e.GetCurrTarget();

        if (ptarget != target) Debug.Log("target has switched from: " + ptarget + " to: " + target);

        if (target == null) yield break;

        yield return e.MoveToTarget(enemy, target);
    }
}
