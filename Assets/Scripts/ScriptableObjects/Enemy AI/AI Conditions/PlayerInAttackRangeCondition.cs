using UnityEngine;

[CreateAssetMenu(fileName = "PlayerInAttackRangeCondition", menuName = "Enemy AI/Conditions/PlayerInAttackRangeCondition")]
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
