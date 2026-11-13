using UnityEngine;

public class GridLoader : MonoBehaviour
{
    //this is a manager class for generating the grid and spawning the entities


    //for helping organise the hirachy of the grid when spawning the tiles
    public GameObject GridParent;

    [Header("Grid Prefabs")]
    //for storing the terrain prefabs to instantiate when generating the grid
    public GameObject[] terrainPrefabs;
    //for storing the players and enemies to spawn them in after grid gen
    public GameObject[] playerPrefabs;
    public GameObject[] enemyPrefabs;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateGrid(15, 15);
    }

    //function to call to generate the grid [can make it more complex ltr]
    public void GenerateGrid(int width, int height)
    {
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 position = new Vector3(x, 0, z);

                GameObject newTile = Instantiate(terrainPrefabs[0], position, Quaternion.identity, GridParent.transform);
            
                GridTile gridTile = newTile.GetComponent<GridTile>();
                gridTile.gridPosition = new Vector2Int(x, z);
            }
        }

        SpawnPlayersAndEnemies();
    }

    //temp function for instantiating players and enemies after grid gen
    public void SpawnPlayersAndEnemies()
    {
        GameObject player = Instantiate(playerPrefabs[0], new Vector3(14, 1, 14), Quaternion.identity);
        GameObject enemy = Instantiate(enemyPrefabs[0], new Vector3(0, 1, 0), Quaternion.identity);

        CharacterController playerController = player.GetComponent<CharacterController>();
        Enemy enemy1 = enemy.GetComponent<Enemy>();

        UIManager.Instance.playerController = playerController;

        

        playerController.SetCurrentTile(GridParent.transform.GetChild(14 * 15 + 14).GetComponent<GridTile>());
        enemy1.SetCurrentTile(GridParent.transform.GetChild(0).GetComponent<GridTile>());
        enemy1.SetPlayer(player.transform);


        //set up complete so start combat[temp]
        GameManager.Instance.StartRound();
    }
}
