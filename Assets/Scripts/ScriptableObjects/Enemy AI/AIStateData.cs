using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "AIStateData", menuName = "Enemy AI/AIStateData")]
public abstract class AIStateData : ScriptableObject
{
    public abstract void EnterState(EnemyAI enemy);

    public abstract IEnumerator TakeTurn(EnemyAI enemy);

    public abstract void ExitState(EnemyAI enemy);

    public abstract AIStateData GetNextState(EnemyAI enemy);
}
