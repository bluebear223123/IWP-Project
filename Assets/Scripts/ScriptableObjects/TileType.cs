using UnityEngine;

[CreateAssetMenu(fileName = "TileType", menuName = "Grid/TileType")]
public class TileType : ScriptableObject
{
    public string tileName;

    public bool isWalkable = true;

    public int movementCost = 1;
}
