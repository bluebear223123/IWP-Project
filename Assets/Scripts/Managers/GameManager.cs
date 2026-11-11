using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;


    public CharacterController[] activeCharacters;

    public int turnCounter = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
        UIManager.Instance.UpdateTurnCounter(turnCounter);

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
