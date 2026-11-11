using UnityEngine;

[CreateAssetMenu(fileName = "TileType", menuName = "Grid/TileType")]
public class TileType : ScriptableObject
{
    //tile type for handling differenttile types in the grid
    public string tileName;

    //for movement options
    [Header("Movement Options")]
    public bool isWalkable = true;

    public int actionCost = 1;
}
