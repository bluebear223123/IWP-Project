using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapData", menuName = "Grid/MapData")]
public class MapData : ScriptableObject
{
    public int width;
    public int height;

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