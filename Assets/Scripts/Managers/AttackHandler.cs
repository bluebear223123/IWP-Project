using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class AttackHandler
{
    //main handler for the attacks that are being performed

    // Returns all tiles where the player can aim
    public List<GridTile> GetValidAttackTiles(Entity attacker, AttackData attack)
    {
        List<GridTile> validTiles = new List<GridTile>();

        GridTile currentTile = attacker.GetCurrentTile();

        if (currentTile == null || attack == null)
            return validTiles; //failed since no attack or unable to get tile so return empty

        // Get every tile in the grid
        GridTile[] allTiles = Object.FindObjectsByType<GridTile>(
            FindObjectsSortMode.None);

        foreach (GridTile tile in allTiles)
        {
            int dx = tile.gridPosition.x - currentTile.gridPosition.x;
            int dz = tile.gridPosition.y - currentTile.gridPosition.y;

            int distance = Mathf.Abs(dx) + Mathf.Abs(dz);

            if (attack is MeleeAttackData melee)
            {
                // Melee: select an adjacent direction
                bool isStraight =
                        (dx == 0 && dz != 0) ||
                        (dz == 0 && dx != 0);

                if (isStraight && distance > 0 && distance <= melee.AttackArea.y)
                    validTiles.Add(tile);
            }
            else if (attack is RangedAttackData ranged)
            {
                if (ranged.RangedType == RangedType.Projectile)
                {
                    // Only allow cardinal directions
                    bool isStraight =
                        (dx == 0 && dz != 0) ||
                        (dz == 0 && dx != 0);

                    if (isStraight && distance <= ranged.MaxRange)
                        validTiles.Add(tile);
                }
                else if (ranged.RangedType == RangedType.Lobbed)
                {
                    // Allow any tile within range
                    if (distance > 0 && distance <= ranged.MaxRange)
                        validTiles.Add(tile);
                }
            }
            else if (attack is SupportAttack support)
            {
                // Allow any tile in range
                if (distance > 0 && distance <= support.MaxRange)
                    validTiles.Add(tile);
            }
            else if (attack is AOEAttackData AOE)
            {
                if (AOE.AreaTargetting == AOETargetting.Normal)
                {
                    // Allow any tile within range
                    if (distance > 0 && distance <= AOE.AOERange)
                        validTiles.Add(tile);
                }
                else if (AOE.AreaTargetting == AOETargetting.Box)
                {
                    //make it a box shapped

                    //do the straight parts first
                    bool isStraight =
                        (dx == 0 && dz != 0) ||
                        (dz == 0 && dx != 0);

                    //add the tiles straight from the center
                    if (isStraight && distance <= AOE.AOERange)
                        validTiles.Add(tile);

                    //then add the remaining tiles
                    if (!validTiles.Contains(tile))
                    {
                        // Allow any tile within range first
                        if (distance > 0 && distance <= AOE.AOERange + 1 && !isStraight)
                            validTiles.Add(tile);
                    }
                }

                //check if it is self damaging if it is then put the tile the player is on as well
                if (AOE.SelfDamaging)
                {
                    if (tile == attacker.GetCurrentTile())
                        validTiles.Add(tile);
                }
            }
        }

        return validTiles;
    }

    // Returns the tiles affected by the attack
    public List<GridTile> GetAffectedTiles(Entity attacker, AttackData attack, GridTile target)
    {
        List<GridTile> affectedTiles = new List<GridTile>();

        if (target == null || attack == null)
            return affectedTiles;

        if (attack is MeleeAttackData melee)
        {
            affectedTiles = GetMeleeArea(attacker.GetCurrentTile(), target, melee.AttackArea);
        }
        else if (attack is RangedAttackData ranged)
        {
            if (ranged.RangedType == RangedType.Projectile)
            {
                affectedTiles = GetStraightPath(attacker.GetCurrentTile(), target);
            }
            else if (ranged.RangedType == RangedType.Lobbed)
            {
                affectedTiles = GetLobbedArea(target, ranged.AOEarea);
            }
        }
        else if (attack is SupportAttack support)
        {
            if (support.SupportType == SupportType.Targetted)
            {
                affectedTiles = GetLobbedArea(target, support.AOEarea);
            }
            else if (support.SupportType == SupportType.Area)
            {
                affectedTiles = GetValidAttackTiles(attacker, attack);
            }
        }
        else if (attack is AOEAttackData AOE)
        {
            affectedTiles = GetValidAttackTiles(attacker, attack);
        }

        return affectedTiles;
    }

    // Execute attack
    public void PerformAttack(Entity attacker, AttackData attack, List<GridTile> affectedTiles)
    {
        foreach (GridTile tile in affectedTiles)
        {
            //deal damage to the tile [would only damage if breakable]
            tile.TileTakeDamage(attack.BaseDamage);

            Collider[] hits = Physics.OverlapBox(
                tile.transform.position + Vector3.up,
                new Vector3(0.4f, 1f, 0.4f));

            foreach (Collider hit in hits)
            {
                Entity entity = hit.GetComponentInParent<Entity>();

                //can calculate damage increase here [based of armour etc]

                if (entity != null)
                {
                    //skip if using aoe attack without self damaging
                    if (attack is AOEAttackData AOE)
                    {
                        if (!AOE.SelfDamaging && entity == attacker)
                            continue;
                    }

                    entity.TakeDamage(attack.BaseDamage);
                    Debug.Log(attacker.name + "dealt damage to " + entity.name + " , they have hp left: " + entity.GetHealth());
                }
            }
        }
    }


    //helpers for getting ranged path
    private List<GridTile> GetStraightPath(GridTile startTile, GridTile targetTile)
    {
        List<GridTile> path = new List<GridTile>();

        if (startTile == null || targetTile == null)
            return path;

        Vector2Int start = startTile.gridPosition;
        Vector2Int end = targetTile.gridPosition;

        int dx = end.x - start.x;
        int dz = end.y - start.y;

        // Must be a straight line
        if (dx != 0 && dz != 0)
            return path;

        int stepX = dx == 0 ? 0 : (dx > 0 ? 1 : -1);
        int stepZ = dz == 0 ? 0 : (dz > 0 ? 1 : -1);

        Vector2Int current = start;

        while (current != end)
        {
            current += new Vector2Int(stepX, stepZ);

            GridTile tile = FindTileAtPosition(current);

            if (tile != null)
                path.Add(tile);
        }

        return path;
    }

    private List<GridTile> GetLobbedArea(GridTile target, Vector2Int area)
    {
        List<GridTile> affectedTiles = new List<GridTile>();

        GridTile[] allTiles = Object.FindObjectsByType<GridTile>(
            FindObjectsSortMode.None);

        int width = area.x;
        int depth = area.y;

        foreach (GridTile tile in allTiles)
        {
            int dx = Mathf.Abs(
                tile.gridPosition.x - target.gridPosition.x);

            int dz = Mathf.Abs(
                tile.gridPosition.y - target.gridPosition.y);

            if (dx <= (width - 1) / 2 &&
                dz <= (depth - 1) / 2)
            {
                affectedTiles.Add(tile);
            }
        }

        return affectedTiles;
    }

    private GridTile FindTileAtPosition(Vector2Int position)
    {
        GridTile[] allTiles = Object.FindObjectsByType<GridTile>(
            FindObjectsSortMode.None);

        foreach (GridTile tile in allTiles)
        {
            if (tile.gridPosition == position)
                return tile;
        }

        return null;
    }


    //helpers for melee direction
    private Vector2Int GetAttackDirection(GridTile attackerTile, GridTile targetTile)
    {
        Vector2Int difference =
            targetTile.gridPosition - attackerTile.gridPosition;

        // Get the dominant direction
        if (Mathf.Abs(difference.x) > Mathf.Abs(difference.y))
        {
            return new Vector2Int(
                difference.x > 0 ? 1 : -1, 0);
        }
        else
        {
            return new Vector2Int(
                0, difference.y > 0 ? 1 : -1);
        }
    }

    private List<GridTile> GetMeleeArea(GridTile attackerTile, GridTile targetTile, Vector2Int area)
    {
        List<GridTile> affectedTiles = new List<GridTile>();

        if (attackerTile == null || targetTile == null)
            return affectedTiles;

        Vector2Int direction =
            GetAttackDirection(attackerTile, targetTile);

        // Calculate perpendicular direction (left/right)
        Vector2Int sideDirection =
            new Vector2Int(-direction.y, direction.x);

        int width = area.x;
        int depth = area.y;

        // Calculate how many tiles extend to each side
        int leftOffset = (width - 1) / 2;
        int rightOffset = width / 2;

        for (int forward = 1; forward <= depth; forward++)
        {
            for (int side = -leftOffset; side <= rightOffset; side++)
            {
                Vector2Int position =
                    attackerTile.gridPosition
                    + direction * forward
                    + sideDirection * side;

                GridTile tile = FindTileAtPosition(position);

                if (tile != null)
                    affectedTiles.Add(tile);
            }
        }

        return affectedTiles;
    }
}
