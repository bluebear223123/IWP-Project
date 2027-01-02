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

    //room list for holding references to all the rooms
    private List<Room> generatedRooms = new List<Room>();
    private bool[,] walkableArea; //keeping track of the walkable areas in the dungeon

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

    //function to call to generate the grid
    public void GenerateGrid()
    {
        if (Maps == null || Maps.Length == 0)
            return;

        MapData currentMap = MapRandomiser();

        if (currentMap == null)
            return;

        spawnedTiles.Clear();

        // Clear previous tiles
        foreach (Transform child in GridParent.transform)
        {
            Destroy(child.gameObject);
        }

        // Clear previous room data
        generatedRooms.Clear();

        // Generate a new random seed
        int seed = Random.Range(0, 100000);

        float seedX = seed * 0.1234f;
        float seedY = seed * 0.5678f;

        //Generate room layouts
        GenerateRooms(currentMap);

        //Carve out room interiors
        CarveRooms(currentMap);

        //Connect rooms using corridors
        GenerateCorridors(currentMap);

        //Generate tiles based on the layout
        for (int x = 0; x < currentMap.width; x++)
        {
            for (int y = 0; y < currentMap.height; y++)
            {
                TileType selectedTile;

                // Outside rooms and corridors = wall
                if (!walkableArea[x, y])
                {
                    selectedTile = currentMap.wallTile;
                }
                else
                {
                    // Apply Perlin noise to walkable areas
                    float hazardNoise = Mathf.PerlinNoise(
                        (x + seedX + 1000f) / currentMap.hazardScale,
                        (y + seedY + 1000f) / currentMap.hazardScale
                    );

                    selectedTile = GetTileType(currentMap, hazardNoise);
                }

                if (selectedTile == null ||
                    selectedTile.tilePrefab == null)
                {
                    Debug.LogWarning(
                        $"Missing tile prefab at ({x}, {y})"
                    );
                    continue;
                }

                Vector2Int gridPosition = new Vector2Int(x, y);

                Vector3 position = new Vector3(
                    x,
                    selectedTile.tilePrefab.transform.position.y,
                    y
                );

                GameObject newTile = Instantiate(
                    selectedTile.tilePrefab,
                    position,
                    selectedTile.tilePrefab.transform.rotation,
                    GridParent.transform
                );

                GridTile gridTile = newTile.GetComponent<GridTile>();

                if (gridTile == null)
                {
                    Debug.LogWarning("Missing GridTile component!");
                    Destroy(newTile);
                    continue;
                }

                gridTile.gridPosition = gridPosition;

                spawnedTiles[gridPosition] = gridTile;
            }
        }

        //Spawn entities
        SpawnPlayersAndEnemies(currentMap);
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

    //for hazard noise generation
    private TileType GetTileType(MapData map, float noise)
    {
        float currentRatio = 0f;

        foreach (TileRatio HazardRatio in map.HazardRatios)
        {
            if (HazardRatio.tileData == null || HazardRatio.tileData.tilePrefab == null)
            {
                continue;
            }

            currentRatio += HazardRatio.ratio;

            if (noise < currentRatio)
            {
                return HazardRatio.tileData;
            }
        }

        // Fallback to the ground
        if (map.HazardRatios.Count > 0)
        {
            for (int i = map.HazardRatios.Count - 1; i >= 0; i--)
            {
                if (map.HazardRatios[i].tileData != null &&
                    map.HazardRatios[i].tileData.tilePrefab != null)
                {
                    return map.groundTile;
                }
            }
        }

        return null;
    }


    //for room and corridors generation
    private void GenerateRooms(MapData map)
    {
        generatedRooms.Clear();

        int targetRoomCount = Random.Range(
            map.minRooms,
            map.maxRooms + 1
        );

        int attempts = 0;

        while (generatedRooms.Count < targetRoomCount &&
               attempts < map.maxRoomAttempts)
        {
            attempts++;

            // Random room dimensions
            int width = Random.Range(
                map.minRoomWidth,
                map.maxRoomWidth + 1
            );

            int height = Random.Range(
                map.minRoomHeight,
                map.maxRoomHeight + 1
            );

            // Random room position
            int x = Random.Range(1, map.width - width);
            int y = Random.Range(1, map.height - height);

            RectInt newBounds = new RectInt(
                x, y, width, height
            );

            // Check for overlap with existing rooms
            bool overlaps = false;

            foreach (Room room in generatedRooms)
            {
                RectInt expandedRoom = new RectInt(
                    room.bounds.x - map.roomPadding,
                    room.bounds.y - map.roomPadding,
                    room.bounds.width + map.roomPadding * 2,
                    room.bounds.height + map.roomPadding * 2
                );

                if (expandedRoom.Overlaps(newBounds))
                {
                    overlaps = true;
                    break;
                }
            }

            // Only add rooms that don't overlap
            if (!overlaps)
            {
                generatedRooms.Add(
                    new Room(newBounds)
                );
            }
        }

        Debug.Log(
            $"Generated {generatedRooms.Count} rooms."
        );
    }

    private void CarveRooms(MapData map)
    {
        walkableArea = new bool[map.width, map.height];

        foreach (Room room in generatedRooms)
        {
            for (int x = room.bounds.xMin;
                 x < room.bounds.xMax; x++)
            {
                for (int y = room.bounds.yMin;
                     y < room.bounds.yMax; y++)
                {
                    walkableArea[x, y] = true;
                }
            }
        }
    }

    private void GenerateCorridors(MapData map)
    {
        for (int i = 0; i < generatedRooms.Count - 1; i++)
        {
            Vector2Int start = generatedRooms[i].GetCenter();
            Vector2Int end = generatedRooms[i + 1].GetCenter();

            // Randomise corridor thickness
            int corridorWidth = Random.Range(
                map.minCorridorWidth,
                map.maxCorridorWidth + 1
            );

            // Horizontal corridor
            int minX = Mathf.Min(start.x, end.x);
            int maxX = Mathf.Max(start.x, end.x);

            for (int x = minX; x <= maxX; x++)
            {
                for (int w = 0; w < corridorWidth; w++)
                {
                    int y = start.y + w;

                    if (x >= 0 && x < map.width &&
                        y >= 0 && y < map.height)
                    {
                        walkableArea[x, y] = true;
                    }
                }
            }

            // Vertical corridor
            int minY = Mathf.Min(start.y, end.y);
            int maxY = Mathf.Max(start.y, end.y);

            for (int y = minY; y <= maxY; y++)
            {
                for (int w = 0; w < corridorWidth; w++)
                {
                    int x = end.x + w;

                    if (x >= 0 && x < map.width &&
                        y >= 0 && y < map.height)
                    {
                        walkableArea[x, y] = true;
                    }
                }
            }
        }
    }

    //helper function for switching tiles
    public void SwitchTiles(GridTile tile)
    {
        if (tile == null) return;

        // Get the grid position
        Vector2Int gridPosition = tile.gridPosition;

        // Check if the tile exists in the dictionary
        if (!spawnedTiles.TryGetValue(gridPosition, out GridTile targettile))
            return;

        // Get the replacement tile data
        TileType spawnedtile = tile.Destroyedtile;

        // Validate the replacement tile
        if (spawnedtile == null || spawnedtile.tilePrefab == null)
        {
            Debug.LogWarning("Replacement tile or prefab is missing!");
            return;
        }

        // Store the original position
        Vector3 position = targettile.transform.position;
        Vector3 Finalpos = new Vector3(position.x, spawnedtile.tilePrefab.transform.position.y, position.z);

        // Destroy the original tile
        Destroy(targettile.gameObject);

        // Instantiate the replacement tile
        GameObject newTile = Instantiate(
            spawnedtile.tilePrefab,
            Finalpos,
            spawnedtile.tilePrefab.transform.rotation,
            GridParent.transform
        );

        // Get the GridTile component
        GridTile gridTile = newTile.GetComponent<GridTile>();

        if (gridTile == null)
        {
            Debug.LogWarning("Missing GridTile component!");
            Destroy(newTile);
            spawnedTiles.Remove(gridPosition);
            return;
        }

        // Assign the grid position
        gridTile.gridPosition = gridPosition;

        // Update the dictionary
        spawnedTiles[gridPosition] = gridTile;
    }
}


//for room setting ups
[System.Serializable]
public class Room
{
    public RectInt bounds;

    public Room(RectInt roomBounds)
    {
        bounds = roomBounds;
    }

    public Vector2Int GetCenter()
    {
        return new Vector2Int(
            bounds.x + bounds.width / 2,
            bounds.y + bounds.height / 2
        );
    }
}
