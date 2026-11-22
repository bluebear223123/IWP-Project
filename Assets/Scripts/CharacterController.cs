using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterController : Entity
{
    [Header("Character Stats")]
    public int maxHealth = 10;
    public int speed = 5;
    public int maxActionPoints = 4;


    //Turn bools
    private bool CanPerformAction = false;
    private bool TurnEnd = false;

    //action bools
    private bool moving = false;
    private bool attacking = false;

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

    private void Awake()
    {
        InitaiseData();

        // Register the player with the GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterEntity(this);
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

    public override IEnumerator TakeTurn()
    {
        // Activate player control
        CanPerformAction = true;
        TurnEnd = false;

        //set the UI to this active player
        UIManager.Instance.playerController = this;

        //move the camera to this active player
        CameraMovement.Instance.SetTarget(this.transform);

        // Reset Action points at the start of turn
        ActionPoints = MaxActionPoints;

        // Wait until the player presses End Turn
        while (!TurnEnd)
        {
            yield return null;
        }

        // Disable player controls
        CanPerformAction = false;
    }

    void Update()
    {
        //dont let the player perform an action if not their turn
        if (!CanPerformAction) return;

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
                    if (selectedPath.Contains(tile))
                    {
                        UndoPath(tile);
                    }
                    else if (IsValidNextTile(tile))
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

    //for undoing the action when clicking on a tile that already exists
    void UndoPath(GridTile tile)
    {
        // Find the index of the clicked tile
        int index = selectedPath.IndexOf(tile);

        // Check if the tile exists in the path
        if (index == -1)
            return;

        // Remove the clicked tile and everything after it
        for (int i = selectedPath.Count - 1; i >= index; i--)
        {
            GridTile removedTile = selectedPath[i];

            // Remove highlight
            removedTile.resetHighlight();

            // Recalculate movement cost
            totalmovementcost -= removedTile.ActionCost;

            // Remove from path
            selectedPath.RemoveAt(i);
        }
    }

    //validates the next tile if it can be added to the list of tiles to move
    bool IsValidNextTile(GridTile tile)
    {
        if (tile == null || !tile.IsWalkable)
            return false;

        // Check action point limit
        if (totalmovementcost >= ActionPoints)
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

        // Check if another entity occupies this tile
        Collider[] hits = Physics.OverlapBox(
            tile.transform.position + Vector3.up,
            new Vector3(0.4f, 0.9f, 0.4f)
        );

        bool occupied = false;

        foreach (Collider hit in hits)
        {
            Entity otherEntity = hit.GetComponentInParent<Entity>();

            if (otherEntity != null && otherEntity != this)
            {
                occupied = true;
                break;
            }
        }

        //return false if occupied so cannot select that tile
        if (occupied)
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

            // Consume action points
            ActionPoints -= targetTile.ActionCost;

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
                            selectedAttackTile.resetHighlight();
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
            if (hit.TryGetComponent(out Entity entity))
            {
                Debug.Log("Hit: " + entity.name); //testing
                //deal damage to the target hit
                entity.TakeDamage(1);
                break;
            }
        }
    }
    #endregion

    #region UI Functions
    public void EnableMovement()
    {
        if (!CanPerformAction) return;

        if (moving) return; //lock if the player already clicked moving

        moving = true; //set it to true to ensure only one moving operation is being performed

        if (ActionPoints <= 0)
        { //add a UI warning for this later
            Debug.Log("No action points remaining!");
            return;
        }

        UIManager.Instance.ToggleConfirmation();

        selectedPath.Clear();
        totalmovementcost = 0;
        currentPathIndex = 0;

        canMove = true;
        confirmMove = false;
    }

    public void ConfirmMovement()
    {
        if (!CanPerformAction) return;

        if (selectedPath.Count == 0)
        { //might not need as confirm only appears when path is selected
            Debug.Log("No movement path selected!");
            return;
        }

        UIManager.Instance.ToggleAction();

        canMove = false;
        confirmMove = true;
        moving = false;
    }

    public void Attack()
    {
        if (!CanPerformAction) return;

        if (attacking) return; //lock attacking so that does not double call the attacking

        attacking = true;

        if (ActionPoints < attackCost)
        { //add a UI warning for this later
            Debug.Log("Not enough action points to attack!");
            return;
        }

        if (confirmMove || isMoving || canMove)
        {
            Debug.Log("Cannot attack while moving!");
            return;
        }

        UIManager.Instance.ToggleConfirmation();

        canAttack = true;
        confirmAttack = false;

        selectedAttackTile = null;
    }

    public void AttackConfirm()
    {
        if (!CanPerformAction) return;

        if (!canAttack || selectedAttackTile == null)
        { //might not need as confirm only appears when direction is selected
            Debug.Log("No attack direction selected!");
            return;
        }

        UIManager.Instance.ToggleAction();

        // Consume action points
        ActionPoints -= attackCost;

        // Execute attack
        PerformAttack(selectedAttackTile);

        // Reset attack selection
        selectedAttackTile.resetHighlight();

        selectedAttackTile = null;

        canAttack = false;
        confirmAttack = false;
        attacking = false;
    }

    public void EndTurn()
    {
        if (!CanPerformAction) return;

        // Disable all player actions
        canMove = false;
        confirmMove = false;
        isMoving = false;
        canAttack = false;
        confirmAttack = false;

        // Reset movement selection
        foreach (GridTile tile in selectedPath)
        {
            if (tile != null)
                tile.resetHighlight();
        }

        // Reset attack selection
        if (selectedAttackTile != null)
        {
            selectedAttackTile.resetHighlight();
            selectedAttackTile = null;
        }

        selectedPath.Clear();

        totalmovementcost = 0;
        currentPathIndex = 0;

        // Signal the end of the player's turn
        TurnEnd = true;
    }

    public void CancelAction()
    {
        if (!CanPerformAction) return;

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

        UIManager.Instance.ToggleAction();

        //reset at canacel so that it would not get stuck
        moving = false;
        attacking = false;
    }
    #endregion

    //death and taking damage
    public override void TakeDamage(int damage)
    {
        Health -= damage;

        //update the health UI
        UIManager.Instance.UpdateCharacterHealth(this);

        if (Health <= 0)
        {
            isDead = true;

            //update the status UI
            UIManager.Instance.UpdateCharacterStatus(this);

            Die();
        }
    }

    public override void Die()
    {   //as of now it is like this [to be edited in the future ]
        //deregister the object before destroying it
        GameManager.Instance.DeRegisterEntity(this);

        Destroy(gameObject);
    }
}
