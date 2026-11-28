using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    // this class is to handle the switching between states for enemies
    private Enemy enemy; //referece to the enemy class

    private AIStateData currentState; //for the current state

    //list to store all the states it can switch between
    private List<AIStateData> availableStates = new List<AIStateData>();

    private void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    public void Initialise(List<AIStateData> states, AIStateData startingState)
    {
        //Set up all the states and starting state
        availableStates = states;

        ChangeState(startingState);
    }

    public IEnumerator TakeTurn()
    {
        if (currentState == null)
            yield break;

        // Check whether the current state should change.
        AIStateData nextState = currentState.GetNextState(this);

        if (nextState != null && nextState != currentState)
        {
            ChangeState(nextState);
        }

        // Execute the current state's behaviour.
        if (currentState != null)
            yield return currentState.TakeTurn(this);
    }

    public void ChangeState(AIStateData newState)
    {
        if (newState == null)
            return;

        // Only allow states assigned to this enemy.
        if (!availableStates.Contains(newState))
        {
            Debug.LogWarning("Enemy does not have this AI state: " + newState.name);
            return;
        }

        currentState?.ExitState(this);

        currentState = newState;

        currentState.EnterState(this);

        Debug.Log(enemy.name + " changed to " + currentState.name);
    }

    public Enemy GetEnemy()
    {
        return enemy;
    }
}
