using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;


    public CharacterController[] activeCharacters;
    public Enemy[] activeEnemies;

    private int turnCounter = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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
}
