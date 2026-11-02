using UnityEngine;

public class GridTile : MonoBehaviour
{
    public Vector2Int gridPosition;

    public TileType tileData;

    private Renderer tileRenderer;
    private Color originalColor;

    public Vector3 WorldPosition => transform.position;

    public bool IsWalkable => tileData.isWalkable;

    public int MovementCost => tileData.movementCost;

    // void Awake()
    // {
    //     tileRenderer = GetComponent<Renderer>();
    //     originalColor = tileData.tileColor;

    //     tileRenderer.material.color = originalColor;
    // }

    // public void SetHighlight(Color color)
    // {
    //     tileRenderer.material.color = color;
    // }

    // public void ResetHighlight()
    // {
    //     tileRenderer.material.color = originalColor;
    // }
}
