using UnityEngine;

[CreateAssetMenu(fileName = "EnemyLowHealthCondition", menuName = "Enemy AI/Conditions/EnemyLowHealthCondition")]
public class EnemyLowHealthCondition : AIConditionData
{
    public override bool IsConditionMet(EnemyAI ai)
    {
        //get the enemy and check if its null
        Enemy enemy = ai.GetEnemy();

        if (enemy == null) return false;

        return enemy.GetHealth() < enemy.GetRetreatHealth();
    }
}
