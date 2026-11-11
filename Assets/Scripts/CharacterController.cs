using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class CharacterController : MonoBehaviour
{
    [Header("Character Stats")]
    public int maxHealth = 10;
    public int speed = 5;
    public int maxActionPoints = 4;

    private int actionPoints;
    private int currentHealth;

    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float YLock = 1f;


    //for movement states
    private GridTile currentTile;
    private List<GridTile> selectedPath = new List<GridTile>();


    private bool canMove = false;
    private bool confirmMove = false;
    private bool isMoving = false;

    private int currentPathIndex = 0;
    private int totalmovementcost = 0;

    [Header("Attack Settings")]
    public int attackCost = 1;

    private bool canAttack = false;
    private bool confirmAttack = false;

    private GridTile selectedAttackTile;

    void Start()
    {
        TurnStart();
        currentHealth = maxHealth;

        // Register the player with the GameManager
        GameManager.Instance.RegisterPlayer(this);

    }

    //intialise the stats for the character
    // public void IntialiseStats
    // {
    //     //as of now empty [will fill when the stats system is implemented] <- cause saving through floors etc
    // }

    //temp as of now to reset the action points at the start of each turn
    public void TurnStart()
    {
        //reset action points
        actionPoints = maxActionPoints;
    }

    //getters and setters for setting the current tile the character is on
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

    #region Movement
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
                        tile.setHighlight(Color.red);
                    }
                    else
                    {
                        Debug.Log("Invalid tile!");
                    }
                }
            }
        }
    }

    //validates the next tile if it can be added to the list of tiles to move
    bool IsValidNextTile(GridTile tile)
    {
        if (tile == null || !tile.IsWalkable)
            return false;

        // Check action point limit
        if (totalmovementcost >= actionPoints)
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

        //tile is valid, increase the total movment cost currently being used
        totalmovementcost += tile.ActionCost;

        return true;
    }

    //for moving throught the selected path of tiles and updates the current tile the character is on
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

            // Consume one action point
            actionPoints--;

            //reset the tiles back to the original color
            targetTile.resetHighlight();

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
    }
    #endregion

    #region Attack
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
                            selectedAttackTile.setHighlight(Color.white);
                        }

                        selectedAttackTile = tile;

                        // Highlight selected attack tile
                        tile.setHighlight(Color.red);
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

    void PerformAttack(GridTile targetTile)
    {
        Vector3 attackPosition = targetTile.transform.position;

        // Check for colliders occupying the target tile
        Collider[] hits = Physics.OverlapBox(
            attackPosition + Vector3.up * 1f,
            new Vector3(0.4f, 1f, 0.4f)
        );

        foreach (Collider hit in hits)
        { //modify later for friendly fire
            if (hit.TryGetComponent(out Enemy enemy))
            {
                //deal damage to the enemy
                enemy.TakeDamage(1);
                break;
            }
        }
    }
    #endregion

    #region UI Functions
    public void EnableMovement()
    {
        if (actionPoints <= 0)
        { //add a UI warning for this later
            Debug.Log("No action points remaining!");
            return;
        }

        selectedPath.Clear();
        totalmovementcost = 0;
        currentPathIndex = 0;

        canMove = true;
        confirmMove = false;
    }

    public void ConfirmMovement()
    {
        if (selectedPath.Count == 0)
        { //might not need as confirm only appears when path is selected
            Debug.Log("No movement path selected!");
            return;
        }

        canMove = false;
        confirmMove = true;
    }

    public void Attack()
    {
        if (actionPoints < attackCost)
        { //add a UI warning for this later
            Debug.Log("Not enough action points to attack!");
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
    }

    public void AttackConfirm()
    {
        if (!canAttack || selectedAttackTile == null)
        { //might not need as confirm only appears when direction is selected
            Debug.Log("No attack direction selected!");
            return;
        }

        // Consume action points
        actionPoints -= attackCost;

        // Execute attack
        PerformAttack(selectedAttackTile);

        // Reset attack selection
        selectedAttackTile.resetHighlight();

        selectedAttackTile = null;

        canAttack = false;
        confirmAttack = false;
    }

    public void EndTurn()
    {
        canMove = false;
        confirmMove = false;
        isMoving = false;
        canAttack = false;
        confirmAttack = false;

        selectedPath.Clear();
        totalmovementcost = 0;
        currentPathIndex = 0;

        TurnStart(); // Reset action points for the next turn
    }

    public void CancelAction()
    {
        if (canMove)
        {
            // Reset movement selection
            foreach (GridTile tile in selectedPath)
            {
                tile.resetHighlight();
            }

            selectedPath.Clear();
            totalmovementcost = 0;
            currentPathIndex = 0;

            canMove = false;
            confirmMove = false;
        }
        else if (canAttack)
        {
            // Reset attack selection
            if (selectedAttackTile != null)
            {
                selectedAttackTile.resetHighlight();
                selectedAttackTile = null;
            }

            canAttack = false;
            confirmAttack = false;
        }
    }
    #endregion
}
