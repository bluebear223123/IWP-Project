using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    //reference to the enemy stats scriptable object
    [Header("Enemy Stats")]
    public EnemyStats enemyStats;
    public int health;

    [Header("Enemy AI")]
    public Transform player;
    public int attackDamage = 10;
    public int attackRange = 1;
    public float moveSpeed = 3f;

    [Header("Movement")]
    private GridTile currentTile;
    private bool isTakingTurn = false;

void Start()
    {
        health = enemyStats.maxhealth;

        // Register enemy with handler
        EnemyHandler handler = EnemyHandler.instance;

        if (handler != null)
        {
            handler.RegisterEnemy(this);
        }
    }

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

    public IEnumerator TakeTurn()
    {
        Debug.Log("Enemy is taking its turn!");
        if (isTakingTurn || player == null || currentTile == null)
            yield break;

        isTakingTurn = true;

        // Check whether player is within attack range
        if (IsPlayerInRange())
        {
            Debug.Log("Enemy attacking!");
            AttackPlayer();
        }
        else
        {
            Debug.Log("Enemy moving!");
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

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Destroy(gameObject);
    }
}
