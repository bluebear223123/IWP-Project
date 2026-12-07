using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

[CreateAssetMenu(fileName = "AssistAIData", menuName = "Enemy AI/States/AssistAIData")]
public class AssistAIData : AIStateData
{
    public override void EnterState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Entering Assist State");
    }

    public override void ExitState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Exiting Assist State");
    }

    public override IEnumerator TakeTurn(EnemyAI enemy)
    {
        throw new System.NotImplementedException();
    }
}
