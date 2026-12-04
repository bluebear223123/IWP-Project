using UnityEngine;

[CreateAssetMenu(fileName = "PlayerInChaseRangeCondition", menuName = "Enemy AI/Conditions/PlayerInChaseRangeCondition")]
public class PlayerInChaseRangeCondition : AIConditionData
{
    public override bool IsConditionMet(EnemyAI ai)
    {
        Enemy enemy = ai.GetEnemy();

        if (enemy == null)
            return false;

        CharacterController target = enemy.PlayerInChaseRange(EnemyAIManager.Instance.GetPlayerList());

        if (target == null)
            return false;

        enemy.SetTarget(target);

        return true;
    }
}
