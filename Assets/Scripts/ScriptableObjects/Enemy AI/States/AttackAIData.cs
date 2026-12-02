using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "Enemy AI/States/AttackAIData")]
public class AttackAIData : AIStateData
{
    public override void EnterState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Entering Attacking State");
    }

    public override void ExitState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Exiting Attacking State");
    }

    public override IEnumerator TakeTurn(EnemyAI enemy)
    {
        Enemy e = enemy.GetEnemy();

        Entity target = e.GetTargetInRange();

        if (e == null || target == null)
            yield break;

        AttackData selectedAttack = e.GetBestAttack(target);

        if (selectedAttack == null)
        {
            Debug.Log(e.name + " has no suitable attack.");
            yield break;
        }

        e.AttackTarget(target, selectedAttack);
    }
}
