using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "WanderData", menuName = "Enemy AI/States/WanderAIData")]
public class WanderAIData : AIStateData
{
    public override void EnterState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Entering Wandering State");
    }

    public override void ExitState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Exiting Wandering State");
    }

    public override IEnumerator TakeTurn(EnemyAI enemy)
    {
        //move towards a target [from the AImanager] (currently random first for testing)

        throw new System.NotImplementedException();
    }
}
