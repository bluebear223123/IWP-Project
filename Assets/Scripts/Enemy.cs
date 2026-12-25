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
    private CharacterController Target = null;

    //for moving and taking the turn
    public float moveSpeed = 3f;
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

        //reduce attack cd
        ReduceAttackCooldowns();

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
            if (tile == null || !tile.tileData.HasTrait(TileTraits.Walkable))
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

            if (!IsTileOccupied(tile))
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

    private List<GridTile> FindPath(GridTile start, GridTile destination)
    {
        List<GridTile> openList = new List<GridTile>();
        HashSet<GridTile> closedList = new HashSet<GridTile>();

        Dictionary<GridTile, GridTile> cameFrom = new Dictionary<GridTile, GridTile>();

        Dictionary<GridTile, int> gScore = new Dictionary<GridTile, int>();

        Dictionary<GridTile, int> fScore = new Dictionary<GridTile, int>();

        GridTile[] allTiles = FindObjectsByType<GridTile>(
            FindObjectsSortMode.None
        );

        openList.Add(start);

        gScore[start] = 0;
        fScore[start] = GetHeuristic(start, destination);

        while (openList.Count > 0)
        {
            // Find tile with lowest F cost
            GridTile current = openList[0];

            foreach (GridTile tile in openList)
            {
                if (fScore[tile] < fScore[current])
                    current = tile;
            }

            // Destination reached
            if (current == destination)
                return ReconstructPath(cameFrom, current);

            openList.Remove(current);
            closedList.Add(current);

            // Check neighbouring tiles
            foreach (GridTile neighbour in GetNeighbours(current, allTiles))
            {
                if (closedList.Contains(neighbour))
                    continue;

                int tentativeGScore =
                    gScore[current] + neighbour.ActionCost;

                if (!gScore.ContainsKey(neighbour) ||
                    tentativeGScore < gScore[neighbour])
                {
                    cameFrom[neighbour] = current;

                    gScore[neighbour] = tentativeGScore;

                    fScore[neighbour] =
                        tentativeGScore +
                        GetHeuristic(neighbour, destination);

                    if (!openList.Contains(neighbour))
                        openList.Add(neighbour);
                }
            }
        }

        // No valid path found
        return null;
    }

    private List<GridTile> ReconstructPath(Dictionary<GridTile, GridTile> cameFrom, GridTile current)
    {
        List<GridTile> path = new List<GridTile>();

        while (cameFrom.ContainsKey(current))
        {
            path.Add(current);
            current = cameFrom[current];
        }

        path.Reverse();

        return path;
    }

    private List<GridTile> GetAttackPositions(Entity target)
    {
        List<GridTile> positions = new List<GridTile>();

        GridTile targetTile = target.GetCurrentTile();

        if (targetTile == null)
            return positions;

        GridTile[] allTiles = FindObjectsByType<GridTile>(
            FindObjectsSortMode.None
        );

        foreach (GridTile tile in allTiles)
        {
            if (tile == null || !tile.tileData.HasTrait(TileTraits.Walkable))
                continue;

            if (tile == targetTile || IsTileOccupied(tile))
                continue;

            int distance =
                Mathf.Abs(tile.gridPosition.x - targetTile.gridPosition.x) +
                Mathf.Abs(tile.gridPosition.y - targetTile.gridPosition.y);

            if (distance > 0 && distance <= 1)
                positions.Add(tile);
        }

        return positions;
    }

    private List<GridTile> GetBestChasePath(Entity target)
    {
        List<GridTile> attackPositions = GetAttackPositions(target);

        List<GridTile> bestPath = null;

        int lowestCost = int.MaxValue;

        foreach (GridTile position in attackPositions)
        {
            List<GridTile> path = FindPath(currentTile, position);

            if (path == null)
                continue;

            int totalCost = 0;

            foreach (GridTile tile in path)
            {
                totalCost += tile.ActionCost;
            }

            if (totalCost < lowestCost)
            {
                lowestCost = totalCost;
                bestPath = path;
            }
        }

        return bestPath;
    }

    public IEnumerator MoveToTarget(EnemyAI ai, CharacterController target)
    {
        while (ActionPoints > 0)
        {
            if (target == null || target.GetCurrentTile() == null)
                yield break;

            // Check whether we can already attack the target
            bool canAttack = false;

            foreach (AttackRuntimeData attack in Attacks)
            {
                if (attack != null && CanUseAttack(attack.attack, target))
                {
                    canAttack = true;
                    break;
                }
            }

            if (canAttack)
                yield break;

            // Calculate the best path towards an attack position
            List<GridTile> path = GetBestChasePath(target);

            if (path == null || path.Count == 0)
                yield break;

            // Follow the path
            foreach (GridTile tile in path)
            {
                // Check whether we have enough AP
                if (ActionPoints < tile.ActionCost)
                    yield break;

                // Move to the next tile
                yield return StartCoroutine(MoveToTile(tile));

                // Spend AP
                ActionPoints -= tile.ActionCost;

                // Check if another state should take over
                if (ai.TryChangeState())
                    yield break;

                // Check whether we can attack now
                foreach (AttackRuntimeData attack in Attacks)
                {
                    if (attack != null && CanUseAttack(attack.attack, target))
                        yield break;
                }

                // Stop if we have run out of AP
                if (ActionPoints <= 0)
                    yield break;
            }
        }
    }

    public AttackData GetBestAttack(Entity target)
    {
        List<AttackData> suitableAttacks = new List<AttackData>();
        List<AttackData> AllAttacks = new List<AttackData>();

        foreach (AttackRuntimeData attack in Attacks)
        {
            if (CanUseAttack(attack.attack, target) && !WillHitAlly(attack.attack, target))
            {
                suitableAttacks.Add(attack.attack);
            }
        }

        if (suitableAttacks.Count > 0)
        {
            return ChooseBestAttack(suitableAttacks, target);
        }

        //fill the list with all attacks
        foreach (AttackRuntimeData attack in Attacks)
        {
            AllAttacks.Add(attack.attack);
        }

        // No suitable attack was found so get best attack out of all the attacks based of score
        return ChooseBestAttack(AllAttacks, target);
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

        //trigger the target tile effect
        targetTile.StepTileEfftect(this);
    }

    //for determining if the enemy can attack the player if they are in range
    public bool CanAttackPlayer()
    {
        foreach (AttackRuntimeData attack in Attacks)
        {
            if (attack == null)
                continue;

            // Check if the enemy has enough Action points
            if (ActionPoints < attack.attack.ActionPointCost)
                continue;

            // Check if the enemy has enoguht Mana
            if (Mana < attack.attack.ManaCost)
                continue;

            // Check if the attack is not on cd
            if (!CanUseAttack(attack))
                continue;

            // Get all tiles this attack can target
            List<GridTile> validTiles = AttackHandler.GetValidAttackTiles(this, attack.attack);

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
            return false;
        }

        Debug.Log("target in range");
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
        foreach (AttackRuntimeData attack in Attacks)
        {
            if (attack == null)
                continue;

            // Check if the enemy has enough Action points
            if (ActionPoints < attack.attack.ActionPointCost)
                continue;

            // Check if the enemy has enoguht Mana
            if (Mana < attack.attack.ManaCost)
                continue;

            // Check if the attack is off cooldown
            if (!CanUseAttack(attack))
                continue;

            // Get all tiles this attack can target
            List<GridTile> validTiles = AttackHandler.GetValidAttackTiles(this, attack.attack);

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

    //helper functions
    private bool IsTileOccupied(GridTile tile)
    {
        Collider[] hits = Physics.OverlapBox(
            tile.transform.position + Vector3.up,
            new Vector3(0.4f, 0.9f, 0.4f)
        );

        foreach (Collider hit in hits)
        {
            Entity otherEntity = hit.GetComponentInParent<Entity>();

            if (otherEntity != null && otherEntity != this)
                return true;
        }

        return false;
    }
    private List<GridTile> GetNeighbours(GridTile current, GridTile[] allTiles)
    {
        List<GridTile> neighbours = new List<GridTile>();

        foreach (GridTile tile in allTiles)
        {
            if (tile == null || tile == current)
                continue;

            int dx = Mathf.Abs(
                tile.gridPosition.x - current.gridPosition.x
            );

            int dz = Mathf.Abs(
                tile.gridPosition.y - current.gridPosition.y
            );

            // Only adjacent tiles
            if (dx + dz != 1)
                continue;

            if (!tile.tileData.HasTrait(TileTraits.Walkable))
                continue;

            if (IsTileOccupied(tile))
                continue;

            neighbours.Add(tile);
        }

        return neighbours;
    }
    private int GetHeuristic(GridTile a, GridTile b)
    {
        return Mathf.Abs(a.gridPosition.x - b.gridPosition.x) +
               Mathf.Abs(a.gridPosition.y - b.gridPosition.y);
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

        Damaged(damage);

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
    public CharacterController GetCurrTarget() { return Target; }
    public EnemyAI GetEnemyAI() { return GetEnemyAI(); }
}
