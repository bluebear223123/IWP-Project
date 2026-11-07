using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class CharacterController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float YLock = 1f;
    public int maxMovementPoints = 4;

    private int movementPoints;

    [Header("Movement State")]
    private GridTile currentTile;
    private List<GridTile> selectedPath = new List<GridTile>();

    private bool canMove = false;
    private bool confirmMove = false;
    private bool isMoving = false;

    private int currentPathIndex = 0;

    void Start()
    {
        movementPoints = maxMovementPoints;

        // // Assign the starting tile
        // Collider[] hits = Physics.OverlapSphere(transform.position, 0.2f);

        // foreach (Collider col in hits)
        // {
        //     if (col.TryGetComponent(out GridTile tile))
        //     {
        //         currentTile = tile;
        //         break;
        //     }
        // }
    }

    public void SetCurrentTile(GridTile tile)
    {
        currentTile = tile;
    }

    void Update()
    {
        // Player is selecting movement tiles
        if (canMove && !confirmMove)
        {
            HandleTileSelection();
        }

        // Player has confirmed their movement
        if (confirmMove && selectedPath.Count > 0)
        {
            MoveAlongPath();
        }
    }

    void HandleTileSelection()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(
                Mouse.current.position.ReadValue()
            );

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.TryGetComponent(out GridTile tile))
                {
                    if (IsValidNextTile(tile))
                    {
                        selectedPath.Add(tile);

                        // Highlight selected tile
                        tile.GetComponent<Renderer>().material.color = Color.red;

                        Debug.Log("Selected tile: " + tile.gridPosition);
                        Debug.Log("Movement points used: " + selectedPath.Count);
                    }
                    else
                    {
                        Debug.Log("Invalid tile!");
                    }
                }
            }
        }
    }

    bool IsValidNextTile(GridTile tile)
    {
        if (tile == null || !tile.IsWalkable)
            return false;

        // Check movement point limit
        if (selectedPath.Count >= movementPoints)
            return false;

        // Get the previous tile in the path
        GridTile previousTile = currentTile;

        if (selectedPath.Count > 0)
        {
            previousTile = selectedPath[selectedPath.Count - 1];
        }

        // Check if the next tile is adjacent
        int xDifference = Mathf.Abs(
            tile.gridPosition.x - previousTile.gridPosition.x
        );

        int zDifference = Mathf.Abs(
            tile.gridPosition.y - previousTile.gridPosition.y
        );

        // Only allow horizontal and vertical movement
        if (xDifference + zDifference != 1)
            return false;

        // Prevent selecting the same tile twice
        if (selectedPath.Contains(tile))
            return false;

        return true;
    }

    void MoveAlongPath()
    {
        GridTile targetTile = selectedPath[currentPathIndex];

        Vector3 targetPosition = new Vector3(
            targetTile.transform.position.x,
            YLock,
            targetTile.transform.position.z
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            // Snap to target
            transform.position = targetPosition;

            // Update current tile
            currentTile = targetTile;

            // Consume one movement point
            movementPoints--;

            currentPathIndex++;

            // Check if the entire path is completed
            if (currentPathIndex >= selectedPath.Count)
            {
                FinishMovement();
            }
        }
    }

    void FinishMovement()
    {
        isMoving = false;
        confirmMove = false;
        canMove = false;

        selectedPath.Clear();
        currentPathIndex = 0;

        Debug.Log("Movement completed!");
        Debug.Log("Remaining movement points: " + movementPoints);
    }

    public void EnableMovement()
    {
        if (movementPoints <= 0)
        {
            Debug.Log("No movement points remaining!");
            return;
        }

        selectedPath.Clear();
        currentPathIndex = 0;

        canMove = true;
        confirmMove = false;

        Debug.Log("Movement enabled!");
    }

    public void ConfirmMovement()
    {
        if (selectedPath.Count == 0)
        {
            Debug.Log("No movement path selected!");
            return;
        }

        canMove = false;
        confirmMove = true;

        Debug.Log("Movement confirmed!");
    }

    public void ResetMovementPoints()
    {
        movementPoints = maxMovementPoints;
    }

    public void Attack()
    {
        Debug.Log("Attack");
    }

    public void AttackConfirm()
    {
        Debug.Log("Attack Confirm");
    }
}
