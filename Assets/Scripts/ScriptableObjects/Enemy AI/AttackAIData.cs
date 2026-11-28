using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "Enemy AI/AttackAIData")]
public class AttackAIData : AIStateData
{
    public override void EnterState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Entering Attacking State");
    }

    public override void ExitState(EnemyAI enemy)
    {
        Debug.Log(enemy.name + " ,Exiting Attacking State");
    }

    public override AIStateData GetNextState(EnemyAI enemy)
    {
        //check for the player is in range that the enemy is targetting if not then back to wandering


        return null;
    }

    public override IEnumerator TakeTurn(EnemyAI enemy)
    {
        //do the logics to choose between the attacks that the enemy can take to attack the player

        throw new System.NotImplementedException();
    }
}
