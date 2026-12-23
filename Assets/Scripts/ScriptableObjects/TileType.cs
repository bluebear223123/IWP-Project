using UnityEngine;

[CreateAssetMenu(fileName = "TileType", menuName = "Grid/TileType")]
public class TileType : ScriptableObject
{
    //tile type for handling differenttile types in the grid
    public string tileName;
    public GameObject tilePrefab;

    //for the traits
    [Header("tile Traits")]
    public TileTraits traits;

    //for movement options
    [Header("Movement Options")]
    public int actionCost = 1;

    //for stats that would be used depending on the trait
    [Header("Other stats")]
    public int damageAmount = 0;
    public int tilehealth = 0;
    public TileType DestroyedTile;

    //helper function for getting the traits the tile has
    public bool HasTrait(TileTraits trait)
    {
        return (traits & trait) != 0;
    }
}

[System.Flags]
public enum TileTraits
{
    None = 0,

    Walkable = 1 << 0,
    Wall = 1 << 1,
    DamagesEntity = 1 << 2,
    InstantKillsEntity = 1 << 3,
    CanAttackThrough = 1 << 4,
    Breakable = 1 << 5
}
