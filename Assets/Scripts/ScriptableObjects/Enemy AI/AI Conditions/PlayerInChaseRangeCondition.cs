using UnityEngine;

[CreateAssetMenu(fileName = "PlayerInChaseRangeCondition", menuName = "Enemy AI/Conditions/PlayerInChaseRangeCondition")]
public class PlayerInChaseRangeCondition : AIConditionData
{
    public override bool IsConditionMet(EnemyAI ai)
    {
        return false;
    }
}
