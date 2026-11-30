using UnityEngine;

[CreateAssetMenu(fileName = "PlayerInAttackRangeCondition", menuName = "EnemyAI/Conditions/PlayerInAttackRangeCondition")]
public class PlayerInAttackRangeCondition : AIConditionData
{
    public override bool IsConditionMet(EnemyAI ai)
    {
        Enemy enemy = ai.GetEnemy();

        if (enemy == null) 
            return false;

        return enemy.CanAttackPlayer();
    }
}
