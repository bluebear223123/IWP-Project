using UnityEngine;

public class GridTile : MonoBehaviour
{
    //position on the grid
    public Vector2Int gridPosition;

    //the data of the tile
    public TileType tileData;

    //for switching the tile colors when interacting with it
    private Renderer tileRenderer;
    private Color originalColor;

    //getting the data out from tile data
    public TileTraits Traits => tileData.traits;
    public int ActionCost => tileData.actionCost;
    public int DamageAmt => tileData.damageAmount;
    public int TileHealth => tileData.tilehealth;

    void Awake()
    {
        //save the original color of the tile [in case we want to revert it later]
        tileRenderer = GetComponent<Renderer>();
        originalColor = tileRenderer.material.color;
    }

    //for setting the highlight color of the tile when it is selected
    public void setHighlight(Color color)
    {
        tileRenderer.material.color = color;
    }

    public void resetHighlight()
    {
        tileRenderer.material.color = originalColor;
    }
}
