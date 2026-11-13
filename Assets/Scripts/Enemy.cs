using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    //reference to the enemy stats scriptable object
    [Header("Enemy Stats")]
    public EnemyStats enemyStats;


    [Header("Enemy AI")]
    public Transform player; // change this later for AI sake
    public int attackDamage = 10;
    public int attackRange = 1;
    public float moveSpeed = 3f;

    [Header("Movement")]
    private GridTile currentTile;
    private bool isTakingTurn = false;

    private void Awake()
    {
        //initalise the stats
        MaxHealth = enemyStats.maxhealth;
        Speed = enemyStats.speed;
        MaxActionPoints = enemyStats.totalActionPoints;

        Health = MaxHealth;
    }

    void Start()
    {
        // Register enemy into the GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterEntity(this);
        
    }

    //getters and setters for the current tile and player reference
    public void SetCurrentTile(GridTile tile)
    {
        currentTile = tile;
    }

    public GridTile GetCurrentTile()
    {
        return currentTile;
    }

    public void SetPlayer(Transform playerTransform)
    {
        player = playerTransform;
    }

    //enemey turn logic
    public override IEnumerator TakeTurn()
    {
        if (isTakingTurn || player == null || currentTile == null)
            yield break;

        isTakingTurn = true;

        // Check whether player is within attack range
        if (IsPlayerInRange())
        {
            AttackPlayer();
        }
        else
        {
            // Find available adjacent tiles
            List<GridTile> availableTiles = GetAvailableTiles();

            if (availableTiles.Count > 0)
            {
                // Randomly choose a tile
                GridTile targetTile = availableTiles[
                    Random.Range(0, availableTiles.Count)
                ];

                // Move towards selected tile
                yield return StartCoroutine(MoveToTile(targetTile));
            }
        }

        isTakingTurn = false;
    }

    #region Attacking
    // Check if the player is within attack range
    bool IsPlayerInRange()
    {
        GridTile playerTile = player.GetComponent<CharacterController>().GetCurrentTile();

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
    List<GridTile> GetAvailableTiles()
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

            // Only allow adjacent horizontal or vertical tiles
            if (xDifference + zDifference != 1)
                continue;

            // Check if another enemy occupies this tile
            Collider[] hits = Physics.OverlapBox(
                tile.transform.position + Vector3.up,
                new Vector3(0.4f, 0.9f, 0.4f)
            );

            bool occupied = false;

            foreach (Collider hit in hits)
            {
                Enemy otherEnemy = hit.GetComponentInParent<Enemy>();

                if (otherEnemy != null && otherEnemy != this)
                {
                    occupied = true;
                    break;
                }
            }

            // Check whether player occupies this tile
            if (player != null)
            {
                GridTile playerTile = player.GetComponent<CharacterController>().GetCurrentTile();

                if (tile == playerTile)
                    occupied = true;
            }

            if (!occupied)
            {
                availableTiles.Add(tile);
            }
        }

        return availableTiles;
    }

    IEnumerator MoveToTile(GridTile targetTile)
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
    public void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health <= 0)
        {
            isDead = true;
            Die();
        }
    }

    public void Die()
    {
        //deregister the object before destroying it
        GameManager.Instance.DeRegisterEntity(this);

        Destroy(gameObject);
    }
}
