using UnityEngine;

[CreateAssetMenu(fileName = "TargetPlayerCondition", menuName = "Enemy AI/Conditions/TargetPlayerCondition")]
public class TargetPlayerCondition : AIConditionData
{
    public override bool IsConditionMet(EnemyAI ai)
    {
        //check if the targetting is active due to threat
        if (!ai.GetShouldTarget()) return false;

        //get the enemy
        Enemy enemy = ai.GetEnemy();

        //if enemy is null then dont change
        if (enemy == null) return false;

        //set the target in enemy to the target
        enemy.SetTarget(ai.GetTarget());

        return true;
    }
}
