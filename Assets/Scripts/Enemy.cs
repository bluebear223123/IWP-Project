using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    [Header("Enemy AI")]
    [SerializeField] private EnemyAI enemyAI;

    public Transform player; // change this later for AI sake
    public int attackDamage = 10;
    public int attackRange = 1;
    public float moveSpeed = 3f;

    [Header("Movement")]
    private bool isTakingTurn = false;

    private void Awake()
    {
        InitaiseData();
        Debug.Log(MaxHealth + " " + Name);

        //initalise the enemyAI
        if (GetStats() is EnemyStats enemyStat)
        {
            enemyAI.Initialise(enemyStat.AvailableStates, enemyStat.StartingState);
        }

        // Register enemy into the GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterEntity(this);
    }

    public void SetPlayer(Transform playerTransform)
    {
        player = playerTransform;
    }

    //enemey turn logic
    public override IEnumerator TakeTurn()
    {
        if (isTakingTurn || currentTile == null)
            yield break;

        isTakingTurn = true;

        ActionPoints = MaxActionPoints; //reset actions points at turn start

        yield return StartCoroutine(enemyAI.TakeTurn());

        // Check whether player is within attack range
        //if (IsPlayerInRange())
        //{
        //    AttackPlayer();
        //}
        //else
        //{
        //    // Find available adjacent tiles
        //    List<GridTile> availableTiles = GetAvailableTiles();

        //    if (availableTiles.Count > 0)
        //    {
        //        // Randomly choose a tile
        //        GridTile targetTile = availableTiles[
        //            Random.Range(0, availableTiles.Count)
        //        ];

        //        // Move towards selected tile
        //        yield return StartCoroutine(MoveToTile(targetTile));
        //    }
        //}

        isTakingTurn = false;
    }

    public List<GridTile> GetAvailableTiles()
    {
        List<GridTile> availableTiles = new List<GridTile>();

        GridTile[] allTiles = FindObjectsByType<GridTile>(
            FindObjectsSortMode.None
        );

        foreach (GridTile tile in allTiles)
        {
            if (tile == null || !tile.IsWalkable)
                continue;

            int xDifference = Mathf.Abs(
                tile.gridPosition.x - currentTile.gridPosition.x
            );

            int zDifference = Mathf.Abs(
                tile.gridPosition.y - currentTile.gridPosition.y
            );

            // Only adjacent tiles
            if (xDifference + zDifference != 1)
                continue;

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

            if (!occupied)
                availableTiles.Add(tile);
        }

        return availableTiles;
    }

    public IEnumerator RandomMovement(EnemyAI ai)
    {
        while (ActionPoints > 0)
        {
            // Get available adjacent tiles
            List<GridTile> availableTiles = GetAvailableTiles();

            if (availableTiles.Count == 0)
                yield break;

            // Choose a random tile
            GridTile targetTile = availableTiles[
                Random.Range(0, availableTiles.Count)
            ];

            if (ActionPoints < targetTile.ActionCost)
                yield break;

            // Move to the selected tile
            yield return StartCoroutine(MoveToTile(targetTile));

            // Spend AP after completing movement
            ActionPoints -= targetTile.ActionCost;

            // Check whether a state transition is required
            if (ai.TryChangeState())
            {
                yield break;
            }
        }
    }

    #region Attacking
    // Check if the player is within attack range
    public bool IsPlayerInRange()
    {
        GridTile playerTile = null;

        foreach (CharacterController player in EnemyAIManager.Instance.GetPlayerList())
        {
            playerTile = player.GetCurrentTile();

            if (playerTile != null)
                break;
        }

        if (playerTile == null)
            return false;

        int xDifference = Mathf.Abs(
            currentTile.gridPosition.x - playerTile.gridPosition.x
        );

        int zDifference = Mathf.Abs(
            currentTile.gridPosition.y - playerTile.gridPosition.y
        );

        // Manhattan distance
        return xDifference + zDifference <= attackRange;
    }

    void AttackPlayer()
    {
        Debug.Log("Enemy attacks player!");

        // Connect this to your player's health system.
        // Example:
        // player.GetComponent<PlayerHealth>().TakeDamage(attackDamage);
    }
    #endregion

    #region Movement
    //List<GridTile> GetAvailableTiles()
    //{
    //    List<GridTile> availableTiles = new List<GridTile>();

    //    GridTile[] allTiles = FindObjectsByType<GridTile>(
    //        FindObjectsSortMode.None
    //    );

    //    foreach (GridTile tile in allTiles)
    //    {
    //        if (tile == null || !tile.IsWalkable)
    //            continue;

    //        int xDifference = Mathf.Abs(
    //            tile.gridPosition.x - currentTile.gridPosition.x
    //        );

    //        int zDifference = Mathf.Abs(
    //            tile.gridPosition.y - currentTile.gridPosition.y
    //        );

    //        // Only allow adjacent horizontal or vertical tiles
    //        if (xDifference + zDifference != 1)
    //            continue;

    //        // Check if another entity occupies this tile
    //        Collider[] hits = Physics.OverlapBox(
    //            tile.transform.position + Vector3.up,
    //            new Vector3(0.4f, 0.9f, 0.4f)
    //        );

    //        bool occupied = false;

    //        foreach (Collider hit in hits)
    //        {
    //            Entity otherEntity = hit.GetComponentInParent<Entity>();

    //            if (otherEntity != null && otherEntity != this)
    //            {
    //                occupied = true;
    //                break;
    //            }
    //        }


    //        if (!occupied)
    //        {
    //            availableTiles.Add(tile);
    //        }
    //    }

    //    return availableTiles;
    //}

    public IEnumerator MoveToTile(GridTile targetTile)
    {
        Vector3 targetPosition = new Vector3(
            targetTile.transform.position.x,
            transform.position.y,
            targetTile.transform.position.z
        );

        while (Vector3.Distance(transform.position, targetPosition) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPosition;

        // Update enemy's current tile
        currentTile = targetTile;

        Debug.Log("Enemy moved to: " + currentTile.gridPosition);
    }
    #endregion


    // Health management
    public override void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health <= 0)
        {
            isDead = true;
            Die();
        }
    }

    public override void Die()
    {
        //deregister the object before destroying it
        GameManager.Instance.DeRegisterEntity(this);

        Destroy(gameObject);
    }
}
