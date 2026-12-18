using System.Collections.Generic;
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

        //for spawning entities later
        Dictionary<Vector2Int, GridTile> spawnedTiles = new Dictionary<Vector2Int, GridTile>();

        foreach (MapCellData tile in Currentmap.tiles)
        {
            Vector3 position = new Vector3(tile.gridPosition.x, 0, tile.gridPosition.y);

            GameObject newTile = Instantiate(tile.tileData.tilePrefab, position, Quaternion.identity, GridParent.transform);

            GridTile gridTile = newTile.GetComponent<GridTile>();

            //check if it is null or not
            if (gridTile == null)
            {
                Debug.LogWarning("Tile prefab is missing GridTile!");
                continue;
            }

            gridTile.gridPosition = tile.gridPosition;

            //add to the list
            spawnedTiles[tile.gridPosition] = gridTile;
        }

        SpawnPlayersAndEnemies(Currentmap, spawnedTiles);
    }

    //temp function for instantiating players and enemies after grid gen
    public void SpawnPlayersAndEnemies(MapData map, Dictionary<Vector2Int, GridTile> spawnedTiles)
    {
        //both players and enemies share this occupied list
        HashSet<Vector2Int> occupiedPositions = new HashSet<Vector2Int>();

        //spawn the players
        foreach (GameObject prefab in playerPrefabs)
        {
            if (prefab == null)
                continue;

            if (!TryGetRandomSpawn(map.playerSpawnPoints, occupiedPositions, spawnedTiles, out GridTile spawnTile))
            {
                Debug.LogWarning("Not enough available player spawn points!");
                break;
            }

            Vector3 spawnPosition = spawnTile.transform.position + Vector3.up;

            GameObject player = Instantiate(prefab, spawnPosition, Quaternion.identity);

            CharacterController controller = player.GetComponent<CharacterController>();

            if (controller != null)
            {
                controller.SetCurrentTile(spawnTile);
            }
            else
            {
                Debug.LogWarning("Player prefab is missing CharacterController!");
            }
        }

        //spawn the enemies
        foreach (GameObject prefab in enemyPrefabs)
        {
            if (prefab == null)
                continue;

            if (!TryGetRandomSpawn(map.enemySpawnPoints, occupiedPositions, spawnedTiles, out GridTile spawnTile))
            {
                Debug.LogWarning("Not enough available enemy spawn points!");
                break;
            }

            Vector3 spawnPosition = spawnTile.transform.position + Vector3.up;

            GameObject enemy = Instantiate(prefab, spawnPosition, Quaternion.identity);

            Enemy enemyController = enemy.GetComponent<Enemy>();

            if (enemyController != null)
            {
                enemyController.SetCurrentTile(spawnTile);
            }
            else
            {
                Debug.LogWarning("Enemy prefab is missing Enemy component!");
            }
        }

        //Vector2Int playerspawn1 = GetRandomPlayerSpawn(map);
        //Vector2Int playerspawn2 = GetRandomPlayerSpawn(map);

        //GameObject player = Instantiate(playerPrefabs[0], new Vector3(playerspawn1.x, 1, playerspawn1.y), Quaternion.identity);
        //GameObject enemy = Instantiate(enemyPrefabs[0], new Vector3(0, 1, 0), Quaternion.identity);
        //GameObject player2 = Instantiate(playerPrefabs[1], new Vector3(playerspawn2.x,1,playerspawn2.y), Quaternion.identity);
        //GameObject enemy2 = Instantiate(enemyPrefabs[1], new Vector3(1, 1, 1), Quaternion.identity);

        //CharacterController playerController = player.GetComponent<CharacterController>();
        //CharacterController playerController2 = player2.GetComponent<CharacterController>();
        //Enemy enemy1 = enemy.GetComponent<Enemy>();
        //Enemy enemy2e = enemy2.GetComponent<Enemy>();


        ////UIManager.Instance.playerController = playerController;

        

        //playerController.SetCurrentTile(GridParent.transform.GetChild(14 * 15 + 14).GetComponent<GridTile>());
        //playerController2.SetCurrentTile(GridParent.transform.GetChild(13 * 15 + 13).GetComponent<GridTile>());
        //enemy1.SetCurrentTile(GridParent.transform.GetChild(0).GetComponent<GridTile>());
        //enemy2e.SetCurrentTile(GridParent.transform.GetChild(1 * 15 + 1).GetComponent<GridTile>());

        //set up complete so start combat
        GameManager.Instance.StartRound();
    }

    //help get a random map
    private MapData MapRandomiser()
    {
        int mapindex = Random.Range(0, Maps.Length);

        return Maps[mapindex];
    }

    //returns the random spawn point for entities
    private bool TryGetRandomSpawn(List<Vector2Int> spawnPoints, HashSet<Vector2Int> occupiedPositions, Dictionary<Vector2Int, GridTile> spawnedTiles, out GridTile selectedTile)
    {
        selectedTile = null;

        if (spawnPoints == null || spawnPoints.Count == 0)
            return false;

        // Filter out occupied positions and positions without tiles
        List<Vector2Int> availablePositions = new List<Vector2Int>();

        foreach (Vector2Int position in spawnPoints)
        {
            if (occupiedPositions.Contains(position))
                continue;

            if (!spawnedTiles.ContainsKey(position))
                continue;

            availablePositions.Add(position);
        }

        if (availablePositions.Count == 0)
            return false;

        // Choose a random available position
        int randomIndex = Random.Range(0, availablePositions.Count);

        Vector2Int selectedPosition = availablePositions[randomIndex];

        selectedTile = spawnedTiles[selectedPosition];

        // Mark this position as occupied
        occupiedPositions.Add(selectedPosition);

        return true;
    }
}
