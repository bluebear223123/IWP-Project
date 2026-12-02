using UnityEngine;

[CreateAssetMenu(fileName = "TargetPlayerCondition", menuName = "Enemy AI/Conditions/TargetPlayerCondition")]
public class TargetPlayerCondition : AIConditionData
{
    public override bool IsConditionMet(EnemyAI ai)
    {
        return ai.GetShouldTarget();
    }
}
