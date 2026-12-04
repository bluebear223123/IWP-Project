using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class Enemy : Entity
{
    [Header("Enemy AI")]
    [SerializeField] private EnemyAI enemyAI;

    //AI settings for certain state switches
    private float RetreatThreashold;
    private Vector2Int ChaseRange;

    //AI Targetting
    private CharacterController Target;

    public int attackDamage = 10;
    public int attackRange = 1;
    public float moveSpeed = 3f;

    [Header("Movement")]
    private bool isTakingTurn = false;

    private void Awake()
    {
        InitaiseData();

        //initalise the enemyAI and enemy ai stettings
        if (GetStats() is EnemyStats enemyStat)
        {
            enemyAI.Initialise(enemyStat.AvailableStates, enemyStat.StartingState);
            AIinitalise(enemyStat);
        }

        // Register enemy into the GameManager
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterEntity(this);
    }

    //enemey turn logic
    public override IEnumerator TakeTurn()
    {
        if (isTakingTurn || currentTile == null)
            yield break;

        isTakingTurn = true;

        ActionPoints = MaxActionPoints; //reset actions points at turn start

        //regen mana
        int ManaRegen = RegenStat(MaxMana, Mana, ManaRegenAmt);
        Mana += ManaRegen;

        yield return StartCoroutine(enemyAI.TakeTurn());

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

    public IEnumerator MoveToTarget(EnemyAI ai, CharacterController target)
    {
        while (ActionPoints > 0)
        {
            // Get available adjacent tiles
            List<GridTile> availableTiles = GetAvailableTiles();

            if (availableTiles.Count == 0)
                yield break;

            // Select the tile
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

    public AttackData GetBestAttack(Entity target)
    {
        List<AttackData> suitableAttacks = new List<AttackData>();

        foreach (AttackData attack in Attacks)
        {
            if (CanUseAttack(attack, target) && !WillHitAlly(attack, target))
            {
                suitableAttacks.Add(attack);
            }
        }

        if (suitableAttacks.Count > 0)
        {
            return ChooseBestAttack(suitableAttacks, target);
        }

        // No suitable attack was found so get best attack out of all the attacks based of score
        return ChooseBestAttack(Attacks, target);
    }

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

    //for determining if the enemy can attack the player if they are in range
    public bool CanAttackPlayer()
    {
        foreach (AttackData attack in Attacks)
        {
            if (attack == null)
                continue;

            // Check if the enemy has enough Action points
            if (ActionPoints < attack.ActionPointCost)
                continue;

            // Check if the enemy has enoguht Mana
            if (Mana < attack.ManaCost)
                continue;

            // Get all tiles this attack can target
            List<GridTile> validTiles = AttackHandler.GetValidAttackTiles(this, attack);

            // Check whether a player occupies any of those tiles
            foreach (CharacterController player in EnemyAIManager.Instance.GetPlayerList())
            {
                GridTile playerTile = player.GetCurrentTile();

                if (playerTile == null)
                    continue;

                if (validTiles.Contains(playerTile))
                {
                    Debug.Log("Player found in range");
                    return true;
                }
            }
        }

        return false;
    }

    private bool CanUseAttack(AttackData attack, Entity target)
    {
        if (ActionPoints < attack.ActionPointCost)
            return false;

        if (Mana < attack.ManaCost)
            return false;

        // Add range and cooldown checks here.
        List<GridTile> validTiles = AttackHandler.GetValidAttackTiles(this, attack);

        // Check whether the target occupies any of those tiles
        GridTile playerTile = target.GetCurrentTile();

        if (playerTile == null)
            return false;

        if (!validTiles.Contains(playerTile))
        {
            Debug.Log("target not in range");
            return false;
        }


        return true;
    }

    private bool WillHitAlly(AttackData attack, Entity target)
    {
        List<GridTile> affectedTiles = AttackHandler.GetAffectedTiles(this, attack, target.GetCurrentTile());

        foreach (GridTile tile in affectedTiles)
        {
            Collider[] hits = Physics.OverlapBox(
                tile.transform.position + Vector3.up,
                new Vector3(0.4f, 1f, 0.4f));

            foreach (Collider hit in hits)
            {
                Entity entity = hit.GetComponentInParent<Entity>();

                if (entity == null)
                    continue;

                if (entity == this)
                    return true;

                if (entity is Enemy)
                    return true;
            }
        }

        return false;
    }


    private static AttackData ChooseBestAttack(List<AttackData> attacks, Entity target)
    {
        AttackData bestAttack = null;
        float highestScore = float.MinValue;

        foreach (AttackData attack in attacks)
        {
            float score = attack.BaseDamage;

            // Prefer attacks that cost less AP.
            score -= attack.ActionPointCost * 2;

            // Prefer attacks that cost less mana.
            score -= attack.ManaCost;

            if (score > highestScore)
            {
                highestScore = score;
                bestAttack = attack;
            }
        }

        return bestAttack;
    }

    public void AttackTarget(Entity target, AttackData attack)
    {
        List<GridTile> affectedAttackTiles = AttackHandler.GetAffectedTiles(this, attack, target.GetCurrentTile());

        AttackHandler.PerformAttack(this, attack, affectedAttackTiles);
    }

    public Entity GetTargetInRange()
    {
        foreach (AttackData attack in Attacks)
        {
            if (attack == null)
                continue;

            // Check if the enemy has enough Action points
            if (ActionPoints < attack.ActionPointCost)
                continue;

            // Check if the enemy has enoguht Mana
            if (Mana < attack.ManaCost)
                continue;

            // Get all tiles this attack can target
            List<GridTile> validTiles = AttackHandler.GetValidAttackTiles(this, attack);

            // Check whether a player occupies any of those tiles
            foreach (CharacterController player in EnemyAIManager.Instance.GetPlayerList())
            {
                GridTile playerTile = player.GetCurrentTile();

                if (playerTile == null)
                    continue;

                if (validTiles.Contains(playerTile))
                {
                    Debug.Log("Player found in range");
                    return (Entity)player;
                }
            }
        }

        return null;
    }

    //for switching over to chase state
    public CharacterController PlayerInChaseRange(List<CharacterController> players)
    {
        GridTile enemyTile = GetCurrentTile();

        if (enemyTile == null)
            return null;

        CharacterController closestPlayer = null;
        int closestDistance = int.MaxValue;

        foreach (CharacterController player in players)
        {
            if (player == null)
                continue;

            GridTile playerTile = player.GetCurrentTile();

            if (playerTile == null)
                continue;

            // Calculate distance between enemy and player
            int dx = Mathf.Abs(
                playerTile.gridPosition.x - enemyTile.gridPosition.x);

            int dz = Mathf.Abs(
                playerTile.gridPosition.y - enemyTile.gridPosition.y);

            // Check whether player is within rectangular chase range
            if (dx <= ChaseRange.x && dz <= ChaseRange.y)
            {
                // Find the closest player
                int distance = dx + dz;

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPlayer = player;
                }
            }
        }

        return closestPlayer;
    }


    //extra initalisation for enemy exclusive data
    private void AIinitalise(EnemyStats Estats)
    {
        RetreatThreashold = Estats.RetreatThreashold;
        ChaseRange = Estats.ChaseRange;
    }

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

    //Setters to set the variables
    public void SetTarget(CharacterController target) { Target = target; }

    //getters to get variables
    public float GetRetreatHealth() { return MaxHealth * RetreatThreashold; }
}
