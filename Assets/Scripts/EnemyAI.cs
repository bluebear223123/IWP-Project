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
        AIStateData nextState = GetNextState();

        if (nextState != null && nextState != currentState)
        {
            ChangeState(nextState);
        }

        if (enemy.GetIsDead()) yield break;

        // Execute the current state's behaviour.
        if (currentState != null)
            yield return currentState.TakeTurn(this);
    }
    public void ChangeState(AIStateData newState)
    {
        Debug.Log(newState.ToString());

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

        Debug.Log("Change success");

        //Debug.Log(enemy.name + " changed to " + currentState);
    }

    public AIStateData GetNextState()
    {
        if (currentState == null)
            return null;

        // Sort transitions by priority, highest first.
        List<AITransition> transitions =
            currentState.Transitions;

        List<AITransition> sortedTransitions =
            new List<AITransition>(transitions);

        sortedTransitions.Sort(
            (a, b) => b.Priority.CompareTo(a.Priority)
        );

        foreach (AITransition transition in sortedTransitions)
        {
            if (transition.TargetState == null ||
                transition.Condition == null)
                continue;

            // Check whether enemy has this state.
            if (!availableStates.Contains(transition.TargetState))
                continue;

            // Check whether enemy is already in this state
            if (transition.TargetState == currentState)
                continue;

            // Check whether condition is fulfilled.
            if (transition.Condition.IsConditionMet(this) == transition.Criteria)
            {
                Debug.Log("Transition criteria met for " + transition);
                return transition.TargetState;
            }
        }

        return null;
    }

    public bool TryChangeState()
    {
        AIStateData nextstate = GetNextState();
        
        if (nextstate != null)
        {
            ChangeState(nextstate);
            return true;
        }
        
        return false;
    }

    //getter functions
    public Enemy GetEnemy() { return enemy; }

    public bool GetShouldTarget() { return EnemyAIManager.Instance.GetShouldTarget(); }

    public CharacterController GetTarget() { return EnemyAIManager.Instance.GetHighestTarget(); }
    public AIStateData GetCurrentState() { return  currentState; }
}
