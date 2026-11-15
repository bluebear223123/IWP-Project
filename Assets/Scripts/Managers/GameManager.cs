using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class GameManager : MonoBehaviour
{
    //Incharge of handling the flow of the game
    public static GameManager Instance; //the instance of game manager

    //for turn order
    public List<Entity> TurnOrder = new List<Entity>();
    public Entity CurrentTurn;

    private int RoundCounter;
    private bool isBattling = false;

    public CharacterController[] activeCharacters;

    public int turnCounter = 0;

    
    void Awake()
    {
        //create the instance
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //for registering and de-registering entities
    public void RegisterEntity(Entity entity)
    {
        //check the list that this entity has not been added
        if (!TurnOrder.Contains(entity))
            TurnOrder.Add(entity);
    }

    public void DeRegisterEntity(Entity entity)
    {
        //check if the entity is null or not
        if (entity == null)
            return;

        //remove the entity
        TurnOrder.Remove(entity);

        // If the entity is currently taking its turn
        if (CurrentTurn == entity)
        {
            CurrentTurn = null;
        }
    }

    
    //for the gameplay
    public void StartRound()
    {
        if (!isBattling)
            StartCoroutine(IntiateCombat());
    }

    private IEnumerator IntiateCombat()
    {
        Debug.Log(TurnOrder.Count);
        //set off the lock to prevent multi calls
        isBattling = true;

        //set up the round counter
        RoundCounter = 1;
        UIManager.Instance.UpdateRoundCounter(RoundCounter);

        //the loop that handles combat
        while (isBattling)
        {
            //check if they are alive or not cleaned properly
            TurnOrder.RemoveAll(e => e == null || e.GetIsDead());

            //if there is nothing in the list then break
            if (TurnOrder.Count == 0)
                break;

            //sort the list on start
            TurnOrder = TurnOrder.OrderByDescending(e => e.GetSpeed()).ToList();

            //reset current turn in case it did not reset
            CurrentTurn = null;

            //now the list is sorted look through the list and find the next active participant
            foreach (Entity entity in TurnOrder)
            { //from top to bottom
                if (!entity.GetHasActed())
                { //get the first entity that hasacted is false
                    CurrentTurn = entity;
                    break;
                }
            }

            //now check if the currentturn is null or not
            if (CurrentTurn != null)
            { //not null so perform turn
                Entity actingEntity = CurrentTurn;

                Debug.Log(actingEntity.name + " is taking their turn");

                //update the turn UI [to show active turn etc]

                //toggle the indcator [activate it]
                actingEntity.ToggleIndicator(true);

                //take the turn
                yield return StartCoroutine(actingEntity.TakeTurn());

                // Mark turn as completed
                if (TurnOrder.Contains(actingEntity))
                {
                    actingEntity.SetHasActed(true);
                }

                //toggle the indcator [disable it]
                actingEntity.ToggleIndicator(false);

                //reset the current turn for the next cycle
                CurrentTurn = null;
            }
            else
            { //is null so there is no one else who has not acted
                //end the round and update UI
                RoundCounter++;
                UIManager.Instance.UpdateRoundCounter(RoundCounter);
            
                //reset all the acted
                foreach(Entity entity in TurnOrder)
                {
                    entity.SetHasActed(false);
                }
            }
        }

        //battle is over so reset
        CurrentTurn = null;
        isBattling = false;
    }


    //for registering players into the game manager
    public void RegisterPlayer(CharacterController player)
    {
        //add the player to the list of active characters [temp]
        System.Array.Resize(ref activeCharacters, activeCharacters.Length + 1);
        activeCharacters[activeCharacters.Length - 1] = player;
    }
    
    public void EndTurn()
    {
        StartCoroutine(HandleEndTurn());
    }

    IEnumerator HandleEndTurn()
    {
        //update the turn counter and UI
        turnCounter++;
        //UIManager.Instance.UpdateTurnCounter(turnCounter);

        //handle enemy turns here
        foreach (Enemy enemy in EnemyHandler.instance.enemies)
        {
            if (enemy != null)
            {
                yield return StartCoroutine(enemy.TakeTurn());
            }
        }
    }
}
