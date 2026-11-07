using UnityEngine;

public class GridLoader : MonoBehaviour
{
    //this is a manager class for all terrain things that can be used to make a map
    public GameObject[] terrainPrefabs;

    //for storing the players and enemies to spawn them in after grid gen
    public GameObject[] playerPrefabs;
    public GameObject[] enemyPrefabs;

    public GameObject GridParent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateGrid(15, 15);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //function to call to generate the grid [can make it more complex ltr]
    public void GenerateGrid(int width, int height)
    {
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 position = new Vector3(x, 0, z);

                Instantiate(terrainPrefabs[0], position, Quaternion.identity, GridParent.transform);
            }
        }

        SpawnPlayersAndEnemies();
    }

    //temp function for instantiating players and enemies after grid gen
    public void SpawnPlayersAndEnemies()
    {
        GameObject player = Instantiate(playerPrefabs[0], new Vector3(14, 1, 14), Quaternion.identity);

        UIManager.Instance.playerController = player.GetComponent<CharacterController>();

        GameObject enemy = Instantiate(enemyPrefabs[0], new Vector3(0, 1, 0), Quaternion.identity);
    }
}
