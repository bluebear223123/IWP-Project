using UnityEngine;

public class GridLoader : MonoBehaviour
{
    //this is a manager class for generating the grid and spawning the entities


    //for helping organise the hirachy of the grid when spawning the tiles
    public GameObject GridParent;

    [Header("Grid Prefabs")]
    //for storing the terrain prefabs to instantiate when generating the grid
    public GameObject[] terrainPrefabs;

    //for storing the maps that could appear
    public MapData[] Maps;

    //for storing the players and enemies to spawn them in after grid gen
    public GameObject[] playerPrefabs;
    public GameObject[] enemyPrefabs;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateGrid();
    }

    //function to call to generate the grid [can make it more complex ltr]
    public void GenerateGrid()
    {
        if (Maps == null || Maps.Length == 0) return;

        MapData Currentmap = MapRandomiser();

        int width = Currentmap.width;
        int height = Currentmap.height;

        foreach (MapCellData tile in Currentmap.tiles)
        {
            Vector3 position = new Vector3(tile.gridPosition.x, 0, tile.gridPosition.y);

            GameObject newTile = Instantiate(tile.tileData.tilePrefab, position, Quaternion.identity, GridParent.transform);

            GridTile gridTile = newTile.GetComponent<GridTile>();
            gridTile.gridPosition = tile.gridPosition;
        }


        //for (int x = 0; x < width; x++)
        //{
        //    for (int z = 0; z < height; z++)
        //    {
        //        Vector3 position = new Vector3(x, 0, z);

        //        GameObject newTile = Instantiate(terrainPrefabs[0], position, Quaternion.identity, GridParent.transform);
            
        //        GridTile gridTile = newTile.GetComponent<GridTile>();
        //        gridTile.gridPosition = new Vector2Int(x, z);
        //    }
        //}

        SpawnPlayersAndEnemies();
    }

    //temp function for instantiating players and enemies after grid gen
    public void SpawnPlayersAndEnemies()
    {
        GameObject player = Instantiate(playerPrefabs[0], new Vector3(14, 1, 14), Quaternion.identity);
        GameObject enemy = Instantiate(enemyPrefabs[0], new Vector3(0, 1, 0), Quaternion.identity);
        GameObject player2 = Instantiate(playerPrefabs[1], new Vector3(13,1,13), Quaternion.identity);
        GameObject enemy2 = Instantiate(enemyPrefabs[1], new Vector3(1, 1, 1), Quaternion.identity);

        CharacterController playerController = player.GetComponent<CharacterController>();
        CharacterController playerController2 = player2.GetComponent<CharacterController>();
        Enemy enemy1 = enemy.GetComponent<Enemy>();
        Enemy enemy2e = enemy2.GetComponent<Enemy>();


        //UIManager.Instance.playerController = playerController;

        

        playerController.SetCurrentTile(GridParent.transform.GetChild(14 * 15 + 14).GetComponent<GridTile>());
        playerController2.SetCurrentTile(GridParent.transform.GetChild(13 * 15 + 13).GetComponent<GridTile>());
        enemy1.SetCurrentTile(GridParent.transform.GetChild(0).GetComponent<GridTile>());
        enemy2e.SetCurrentTile(GridParent.transform.GetChild(1 * 15 + 1).GetComponent<GridTile>());

        //set up complete so start combat[temp]
        GameManager.Instance.StartRound();
    }

    private MapData MapRandomiser()
    {
        int mapindex = Random.Range(0, Maps.Length);

        return Maps[mapindex];
    }
}
