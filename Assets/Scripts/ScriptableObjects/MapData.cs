using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapData", menuName = "Grid/MapData")]
public class MapData : ScriptableObject
{
    public int width;
    public int height;

    public List<MapCellData> tiles = new List<MapCellData>();
}

[System.Serializable]
public class MapCellData
{
    public Vector2Int gridPosition;
    public TileType tileData;
}