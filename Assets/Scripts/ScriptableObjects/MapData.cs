using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapData", menuName = "Grid/MapData")]
public class MapData : ScriptableObject
{
    public int width = 15;
    public int height = 15;

    //wall tile to be used
    public TileType wallTile;
    public TileType groundTile;

    //for hazards
    [Header("Hazard Generation")]
    public float hazardScale = 3f;

    public List<TileRatio> HazardRatios = new List<TileRatio>();

    //room
    [Header("Room Generation")]
    public int minRooms = 4;
    public int maxRooms = 8;

    public int minRoomWidth = 3;
    public int maxRoomWidth = 7;

    public int minRoomHeight = 3;
    public int maxRoomHeight = 7;

    // Minimum spacing between rooms
    public int roomPadding = 1;

    // Number of attempts to place a room
    public int maxRoomAttempts = 100;

    [Header("Corridor Generation")]
    public int minCorridorWidth = 1;
    public int maxCorridorWidth = 3;

    //old logics [might not use?]
    [Header("Player Spawn Points")]
    public List<Vector2Int> playerSpawnPoints = new List<Vector2Int>();

    [Header("Enemy Spawn Points")]
    public List<Vector2Int> enemySpawnPoints = new List<Vector2Int>();
}

[System.Serializable]
public class TileRatio
{
    public TileType tileData;
    
    [Range(0f, 1f)]
    public float ratio;
}