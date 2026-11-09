using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;


    public CharacterController[] activeCharacters;
    public Enemy[] activeEnemies;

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

    // Update is called once per frame
    void Update()
    {
       //handle the turn based system here

    }
    public void EndTurn()
    {
        StartCoroutine(HandleEndTurn());
    }

    IEnumerator HandleEndTurn()
    {
        turnCounter++;
        UIManager.Instance.turnCounter.text = "Turn: " + turnCounter.ToString();
        //handle enemy turns here
        foreach (Enemy enemy in activeEnemies)
        {
            if (enemy != null)
            {
                yield return StartCoroutine(enemy.TakeTurn());
            }
        }
    }
}
