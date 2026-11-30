using UnityEngine;

[CreateAssetMenu(fileName = "PlayerOutOfAttackRangeCondition", menuName = "EnemyAI/Conditions/PlayerOutOfAttackRangeCondition")]
public class PlayerOutOfAttackRangeCondition : AIConditionData
{
    public override bool IsConditionMet(EnemyAI ai)
    {
        Enemy enemy = ai.GetEnemy();

        if (enemy == null)
            return false;

        return !enemy.CanAttackPlayer();
    }
}
