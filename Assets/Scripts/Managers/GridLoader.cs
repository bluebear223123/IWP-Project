using System.Collections.Generic;
using UnityEngine;

public class GridLoader : MonoBehaviour
{
    //this is a manager class for generating the grid and spawning the entities

    public static GridLoader Instance;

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

    //for storing references to all the tiles
    Dictionary<Vector2Int, GridTile> spawnedTiles = new Dictionary<Vector2Int, GridTile>();

    private void Awake()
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

        //clear the dict first
        spawnedTiles.Clear();
        

        foreach (MapCellData tile in Currentmap.tiles)
        {
            Vector3 position = new Vector3(tile.gridPosition.x, tile.tileData.tilePrefab.transform.position.y, tile.gridPosition.y);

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

        SpawnPlayersAndEnemies(Currentmap);
    }

    //temp function for instantiating players and enemies after grid gen
    public void SpawnPlayersAndEnemies(MapData map)
    {
        //both players and enemies share this occupied list
        HashSet<Vector2Int> occupiedPositions = new HashSet<Vector2Int>();

        Vector3 yincrease = new Vector3(0, 2, 0);

        //spawn the players
        foreach (GameObject prefab in playerPrefabs)
        {
            if (prefab == null)
                continue;

            if (!TryGetRandomSpawn(map.playerSpawnPoints, occupiedPositions, out GridTile spawnTile))
            {
                Debug.LogWarning("Not enough available player spawn points!");
                break;
            }

            Vector3 spawnPosition = spawnTile.transform.position + yincrease;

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

            if (!TryGetRandomSpawn(map.enemySpawnPoints, occupiedPositions, out GridTile spawnTile))
            {
                Debug.LogWarning("Not enough available enemy spawn points!");
                break;
            }

            Vector3 spawnPosition = spawnTile.transform.position + yincrease;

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
    private bool TryGetRandomSpawn(List<Vector2Int> spawnPoints, HashSet<Vector2Int> occupiedPositions, out GridTile selectedTile)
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

    public GridTile GetTileAtPosition(Vector2Int position)
    {
        if (spawnedTiles.TryGetValue(position, out GridTile tile))
        {
            return tile;
        }

        return null;
    }
}
