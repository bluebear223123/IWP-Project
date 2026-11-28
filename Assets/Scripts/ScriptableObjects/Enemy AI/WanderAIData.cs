using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "WanderData", menuName = "Enemy AI/WanderAIData")]
public class WanderAIData : AIStateData
{
    [Header("StateSettings")]
    public int DetectionRange;

    public override void EnterState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Entering Wandering State");
    }

    public override void ExitState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Exiting Wandering State");
    }

    public override AIStateData GetNextState(EnemyAI enemy)
    {
        //check in the detection range for enemy to switch to attack

        return null;
    }

    public override IEnumerator TakeTurn(EnemyAI enemy)
    {
        //move towards a target [from the AImanager] (currently random first for testing)

        throw new System.NotImplementedException();
    }
}
