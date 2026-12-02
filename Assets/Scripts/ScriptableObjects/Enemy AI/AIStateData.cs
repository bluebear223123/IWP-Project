using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AIStateData", menuName = "Enemy AI/States/AIStateData")]
public abstract class AIStateData : ScriptableObject
{
    //parent class for all the AI states enemies have
    public List<AITransition> Transitions;


    public abstract void EnterState(EnemyAI enemy);
    public abstract IEnumerator TakeTurn(EnemyAI enemy);
    public abstract void ExitState(EnemyAI enemy);
}

[System.Serializable]
public class AITransition
{
    public AIStateData TargetState;
    public AIConditionData Condition;
    public int Priority;
    public bool Criteria;
}