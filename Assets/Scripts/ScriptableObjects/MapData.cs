using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapData", menuName = "Grid/MapData")]
public class MapData : ScriptableObject
{
    public int width = 15;
    public int height = 15;

    [Header("Perlin Noise Settings")]
    public float noiseScale = 5f;

    [Header("Tile Ratios")]
    public List<TileRatio> tileRatios = new List<TileRatio>();

    //old logics [might not use?]
    [Header("Player Spawn Points")]
    public List<Vector2Int> playerSpawnPoints = new List<Vector2Int>();

    [Header("Enemy Spawn Points")]
    public List<Vector2Int> enemySpawnPoints = new List<Vector2Int>();

    [Header("Tiles")]
    public List<MapCellData> tiles = new List<MapCellData>();
}

[System.Serializable]
public class MapCellData
{
    public Vector2Int gridPosition;
    public TileType tileData;
}

[System.Serializable]
public class TileRatio
{
    public TileType tileData;
    
    [Range(0f, 1f)]
    public float ratio;
}