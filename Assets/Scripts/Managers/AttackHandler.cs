using System.Collections.Generic;
using UnityEngine;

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
            int distance =
                Mathf.Abs(tile.gridPosition.x - currentTile.gridPosition.x) +
                Mathf.Abs(tile.gridPosition.y - currentTile.gridPosition.y);

            if (attack is MeleeAttackData melee)
            {
                // Melee: select an adjacent direction
                if (distance == 1)
                    validTiles.Add(tile);
            }
            else if (attack is RangedAttackData ranged)
            {
                // Ranged: select any tile within range
                if (distance > 0 && distance <= ranged.MaxRange)
                    validTiles.Add(tile);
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
            // Calculate melee attack area
            // TODO: Calculate footprint based on direction
            affectedTiles.Add(target);
        }
        else if (attack is RangedAttackData ranged)
        {
            // Calculate ranged AoE around selected tile
            int width = ranged.AOEarea.x;
            int depth = ranged.AOEarea.y;

            foreach (GridTile tile in
                Object.FindObjectsByType<GridTile>(
                    FindObjectsSortMode.None))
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
        }

        return affectedTiles;
    }

    // Execute attack
    public void PerformAttack(Entity attacker, AttackData attack, List<GridTile> affectedTiles)
    {
        foreach (GridTile tile in affectedTiles)
        {
            Collider[] hits = Physics.OverlapBox(
                tile.transform.position + Vector3.up,
                new Vector3(0.4f, 1f, 0.4f));

            foreach (Collider hit in hits)
            {
                Entity entity = hit.GetComponentInParent<Entity>();

                //can calculate damage increase here [based of armour etc]

                if (entity != null && entity != attacker)
                {
                    entity.TakeDamage(attack.BaseDamage);
                }
            }
        }
    }
}
