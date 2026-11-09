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

    [Header("Attack Settings")]
    public int attackCost = 1;

    private bool canAttack = false;
    private bool confirmAttack = false;

    private GridTile selectedAttackTile;

    void Start()
    {
        TurnStart();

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

    public void TurnStart()
    {
        //reset movement points
        movementPoints = maxMovementPoints;
    }

    public void SetCurrentTile(GridTile tile)
    {
        currentTile = tile;
    }

    public GridTile GetCurrentTile()
    {
        return currentTile;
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

        // Player is selecting an attack direction
        if (canAttack && !confirmAttack)
        {
            HandleAttackSelection();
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

            //change it to white to show passed tiles
            targetTile.GetComponent<Renderer>().material.color = Color.white;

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

    void HandleAttackSelection()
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
                    if (IsValidAttackTile(tile))
                    {
                        // Remove previous highlight if necessary
                        if (selectedAttackTile != null)
                        {
                            selectedAttackTile.GetComponent<Renderer>()
                                .material.color = Color.white;
                        }

                        selectedAttackTile = tile;

                        // Highlight selected attack tile
                        tile.GetComponent<Renderer>().material.color = Color.red;

                        Debug.Log("Attack direction selected: " + tile.gridPosition);
                    }
                    else
                    {
                        Debug.Log("Invalid attack direction!");
                    }
                }
            }
        }
    }

    bool IsValidAttackTile(GridTile tile)
    {
        if (tile == null || currentTile == null)
            return false;

        int xDifference = Mathf.Abs(
            tile.gridPosition.x - currentTile.gridPosition.x
        );

        int zDifference = Mathf.Abs(
            tile.gridPosition.y - currentTile.gridPosition.y
        );

        // Only allow one tile in the four cardinal directions
        if (xDifference + zDifference != 1)
            return false;

        return true;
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

    public void Attack()
    {
        if (movementPoints < attackCost)
        {
            Debug.Log("Not enough movement points to attack!");
            return;
        }

        if (confirmMove || isMoving || canMove)
        {
            Debug.Log("Cannot attack while moving!");
            return;
        }

        canAttack = true;
        confirmAttack = false;

        selectedAttackTile = null;

        Debug.Log("Attack Mode Enabled! Select a direction.");
    }

    public void AttackConfirm()
    {
        if (!canAttack || selectedAttackTile == null)
        {
            Debug.Log("No attack direction selected!");
            return;
        }

        // Consume movement points
        movementPoints -= attackCost;

        // Execute attack
        PerformAttack(selectedAttackTile);

        // Reset attack selection
        selectedAttackTile.GetComponent<Renderer>().material.color = Color.white;

        selectedAttackTile = null;

        canAttack = false;
        confirmAttack = false;

        Debug.Log("Attack completed!");
        Debug.Log("Remaining movement points: " + movementPoints);
    }

    void PerformAttack(GridTile targetTile)
    {
        Debug.Log("Attacking tile: " + targetTile.gridPosition);

        Vector3 attackPosition = targetTile.transform.position;

        // Check for colliders occupying the target tile
        Collider[] hits = Physics.OverlapBox(
            attackPosition + Vector3.up * 1f,
            new Vector3(0.4f, 1f, 0.4f)
        );

        bool enemyFound = false;

        foreach (Collider hit in hits)
        {
            if (hit.TryGetComponent(out Enemy enemy))
            {
                enemy.TakeDamage(1);

                Debug.Log("Enemy hit! Dealt 1 damage.");

                enemyFound = true;
                break;
            }
        }

        if (!enemyFound)
        {
            Debug.Log("No enemy on this tile!");
        }

    }

    public void EndTurn()
    {
        canMove = false;
        confirmMove = false;
        isMoving = false;
        canAttack = false;
        confirmAttack = false;

        selectedPath.Clear();
        currentPathIndex = 0;

        TurnStart(); // Reset movement points for the next turn

        Debug.Log("Turn ended!");
    }

    public void CancelAction()
    {
        if (canMove)
        {
            // Reset movement selection
            foreach (GridTile tile in selectedPath)
            {
                tile.GetComponent<Renderer>().material.color = Color.white;
            }

            selectedPath.Clear();
            currentPathIndex = 0;

            canMove = false;
            confirmMove = false;

            Debug.Log("Movement canceled!");
        }
        else if (canAttack)
        {
            // Reset attack selection
            if (selectedAttackTile != null)
            {
                selectedAttackTile.GetComponent<Renderer>().material.color = Color.white;
                selectedAttackTile = null;
            }

            canAttack = false;
            confirmAttack = false;

            Debug.Log("Attack canceled!");
        }
    }
}
