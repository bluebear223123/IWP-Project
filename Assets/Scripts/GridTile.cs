using UnityEngine;

public class GridTile : MonoBehaviour
{
    public Vector2Int gridPosition;

    public TileType tileData;

    private Renderer tileRenderer;
    private Color originalColor;

    public Vector3 WorldPosition => transform.position;

    public bool IsWalkable => tileData.isWalkable;

    public int ActionCost => tileData.actionCost;

    void Awake()
    {
        //save the original color of the tile [in case we want to revert it later]
        tileRenderer = GetComponent<Renderer>();
        originalColor = tileRenderer.material.color;
    }

    //for setting the highlight color of the tile when it is selected
    public void SetHighlight(Color color)
    {
        tileRenderer.material.color = color;
    }

    public void ResetHighlight()
    {
        tileRenderer.material.color = originalColor;
    }
}
