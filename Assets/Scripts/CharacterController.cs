using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterController : Entity
{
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
    private List<GridTile> selectedPath = new List<GridTile>();

    private bool canMove = false;
    private bool confirmMove = false;
    private bool isMoving = false;

    private int currentPathIndex = 0;
    private int totalmovementcost = 0;

    //attack stuff
    private AttackData selectedAttack;

    private List<GridTile> validAttackTiles = new List<GridTile>();
    private List<GridTile> affectedAttackTiles = new List<GridTile>();

    private bool canAttack = false;
    private bool confirmAttack = false;

    private GridTile selectedAttackTile;

    //for highlighting movment tiles
    private List<GridTile> highlightedMovementTiles = new List<GridTile>();

    private void Awake()
    {
        InitaiseData();

        // Register the player with the GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterEntity(this);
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

        //regen mana points
        int ManaRegen = RegenStat(MaxMana, Mana, ManaRegenAmt);
        Mana += ManaRegen;

        UIManager.Instance.UpdateCharacterMana(this);

        //reduce attack cd
        ReduceAttackCooldowns();

        // Wait until player ends turn or dies
        while (!TurnEnd && !isDead)
        {
            yield return null;
        }

        // Disable player controls
        CanPerformAction = false;

        // Clear player UI reference if still assigned
        if (UIManager.Instance.playerController == this)
        {
            UIManager.Instance.playerController = null;
        }

        yield break;
    }

    void Update()
    {
        //dont let the player perform an action if not their turn
        if (!CanPerformAction) return;

        // Player is selecting movement tiles
        if (canMove && !confirmMove)
        {
            UpdateMovementHighlight();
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

                        //tile is valid, increase the total movment cost currently being used
                        totalmovementcost += tile.ActionCost;

                        // Highlight selected tile
                        tile.setHighlight(Color.green);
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
        if (tile == null || !tile.tileData.HasTrait(TileTraits.Walkable))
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

            //trigger on step effects
            targetTile.StepTileEfftect(this);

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

    private List<GridTile> GetAdjacentTiles(GridTile centerTile)
    {
        List<GridTile> adjacentTiles = new List<GridTile>();

        if (centerTile == null)
            return adjacentTiles;

        Vector2Int currentPosition = centerTile.gridPosition;

        // Four possible directions
        Vector2Int[] directions =
        {
        new Vector2Int(0, 1),  // Up
        new Vector2Int(0, -1), // Down
        new Vector2Int(1, 0),  // Right
        new Vector2Int(-1, 0)  // Left
        };

        foreach (Vector2Int direction in directions)
        {
            Vector2Int targetPosition = currentPosition + direction;

            GridTile adjacentTile =
                GridLoader.Instance.GetTileAtPosition(targetPosition);

            if (adjacentTile != null)
            {
                adjacentTiles.Add(adjacentTile);
            }
        }

        return adjacentTiles;
    }

    void UpdateMovementHighlight()
    {
        // Reset previously highlighted movement tiles
        foreach (GridTile tile in highlightedMovementTiles)
        {
            if (tile != null)
                tile.resetHighlight();
        }

        highlightedMovementTiles.Clear();

        // Keep selected path green
        foreach (GridTile tile in selectedPath)
        {
            tile.setHighlight(Color.green);
        }

        // Find the last tile in the selected path
        GridTile previousTile = currentTile;

        if (selectedPath.Count > 0)
            previousTile = selectedPath[selectedPath.Count - 1];

        // Retrieve adjacent tiles
        List<GridTile> adjacentTiles = GetAdjacentTiles(previousTile);

        foreach (GridTile tile in adjacentTiles)
        {
            if (IsValidNextTile(tile))
            {
                tile.setHighlight(Color.red);
                highlightedMovementTiles.Add(tile);
            }
        }
    }
    #endregion

    #region Attack
    void HandleAttackSelection()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(
                Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.TryGetComponent(out GridTile tile))
                {
                    // Check if the selected tile is valid
                    if (validAttackTiles.Contains(tile))
                    {
                        // Reset previous preview
                        ReselectAttack();

                        selectedAttackTile = tile;

                        // Calculate affected area
                        affectedAttackTiles =
                            AttackHandler.GetAffectedTiles(
                                this,
                                selectedAttack,
                                selectedAttackTile);

                        // Highlight affected tiles green
                        foreach (GridTile affectedTile in affectedAttackTiles)
                        {
                            affectedTile.setHighlight(Color.green);
                        }
                    }
                    else
                    {
                        Debug.Log("Invalid attack position!");
                    }
                }
            }
        }
    }

    void ReselectAttack()
    {
        foreach (GridTile tile in validAttackTiles)
        {
            if (tile != null)
                tile.setHighlight(Color.red);
        }

        foreach (GridTile tile in affectedAttackTiles)
        {
            if (tile != null) 
            { 
                if (validAttackTiles.Contains(tile))
                {
                    tile.setHighlight(Color.red);
                }
                else
                {
                    tile.resetHighlight();
                }
            }
        }

        affectedAttackTiles.Clear();
    }

    void ResetAttackPreview()
    {
        foreach (GridTile tile in validAttackTiles)
        {
            if (tile != null)
                tile.resetHighlight();
        }

        foreach (GridTile tile in affectedAttackTiles)
        {
            if (tile != null)
                tile.resetHighlight();
        }

        affectedAttackTiles.Clear();
    }
    #endregion

    #region UI Functions
    public void EnableMovement()
    {
        if (!CanPerformAction) return;

        if (moving) return; //lock if the player already clicked moving

        if (ActionPoints <= 0)
        { //add a UI warning for this later
            Debug.Log("No action points remaining!");
            return;
        }

        moving = true; //set it to true to ensure only one moving operation is being performed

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

        if (ActionPoints <= 0)
        {
            Debug.Log("No action points remaining!");
            return;
        }

        if (confirmMove || isMoving || canMove)
        {
            Debug.Log("Cannot attack while moving!");
            return;
        }

        attacking = true;

        //select the attacks that are avaliable [off cooldown]
        List<AttackData> AvalibleAttacks = new List<AttackData>();

        foreach (AttackRuntimeData attack in Attacks)
        {
            //check if this attack is on cd or not
            if (CanUseAttack(attack))
            {
                AvalibleAttacks.Add(attack.attack);
            }
        }
        
        //put in the new data into the selection
        UIManager.Instance.ToggleAttackSelection(AvalibleAttacks);
    }

    public void SelectAttack(AttackData attack)
    {
        if (attack == null) return;

        // Check action points cost
        if (ActionPoints < attack.ActionPointCost)
        {
            Debug.Log("Not enough Action Points!");
            return;
        }

        // Check mana cost
        if (Mana < attack.ManaCost)
        {
            Debug.Log("Not enought Mana!");
            return;
        }

        selectedAttack = attack;

        // Calculate valid targeting tiles
        validAttackTiles = AttackHandler.GetValidAttackTiles(this, selectedAttack);

        // Highlight valid targeting tiles
        foreach (GridTile tile in validAttackTiles)
        {
            tile.setHighlight(Color.red);
        }

        UIManager.Instance.ToggleConfirmation();

        canAttack = true;
        confirmAttack = false;

        selectedAttackTile = null;
    }

    public void AttackConfirm()
    {
        if (!CanPerformAction) return;

        if (selectedAttack == null || selectedAttackTile == null)
            return;

        // checking here again
        if (ActionPoints < selectedAttack.ActionPointCost)
            return;

        if (Mana < selectedAttack.ManaCost)
            return;

        // togle the UI
        UIManager.Instance.ToggleAction();

        // Consume AP
        ActionPoints -= selectedAttack.ActionPointCost;

        // Consume Mana
        Mana -= selectedAttack.ManaCost;
        UIManager.Instance.UpdateCharacterMana(this); //update the UI for mana consumption

        //update the targetting data
        EnemyAIManager.Instance.PlayerSkillUsed(this, selectedAttack);

        // Execute attack
        AttackHandler.PerformAttack(
            this,
            selectedAttack,
            affectedAttackTiles);


        // Start the cd of the attack
        StartAttackCooldown(selectedAttack);

        // Reset highlighting
        ResetAttackPreview();
        UIManager.Instance.ClearAttackPreivew();

        // Reset attack variables
        selectedAttack = null;
        selectedAttackTile = null;

        validAttackTiles.Clear();
        affectedAttackTiles.Clear();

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
            ResetAttackPreview();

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

        Damaged(damage);

        // update the health UI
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
    {
        TurnEnd = true;

        //deregister the object before destroying it
        GameManager.Instance.DeRegisterEntity(this);

        Destroy(gameObject);
    }
}
