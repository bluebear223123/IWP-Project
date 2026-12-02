using UnityEngine;

[CreateAssetMenu(fileName = "AIConditionData", menuName = "Enemy AI/Conditions/AIConditionData")]
public abstract class AIConditionData : ScriptableObject
{
    public abstract bool IsConditionMet(EnemyAI ai);
}
