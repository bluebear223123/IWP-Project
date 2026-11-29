using UnityEngine;

[CreateAssetMenu(fileName = "AIConditionData", menuName = "EnemyAI/Conditions/AIConditionData")]
public abstract class AIConditionData : ScriptableObject
{
    public abstract bool IsConditionMet(EnemyAI ai);
}
