using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class GridTile : MonoBehaviour
{
    //position on the grid
    public Vector2Int gridPosition;

    //the data of the tile
    public TileType tileData;

    //for switching the tile colors when interacting with it
    private Renderer tileRenderer;
    private Color originalColor;

    //getting the data out from tile data
    public TileTraits Traits => tileData.traits;
    public int ActionCost => tileData.actionCost;
    public int DamageAmt => tileData.damageAmount;
    public int TileHealth => tileData.tilehealth;
    public TileType Destroyedtile => tileData.DestroyedTile;

    //for taking damage later
    private int CurrTileHealth;

    void Awake()
    {
        //save the original color of the tile [in case we want to revert it later]
        tileRenderer = GetComponent<Renderer>();
        originalColor = tileRenderer.material.color;

        //set up the tile health
        CurrTileHealth = TileHealth;
    }

    //for setting the highlight color of the tile when it is selected
    public void setHighlight(Color color)
    {
        tileRenderer.material.color = color;
    }

    public void resetHighlight()
    {
        tileRenderer.material.color = originalColor;
    }

    //public function to trigger on step effects for tiles
    public void StepTileEfftect(Entity entity)
    {
        //check if entity is null or not
        if (entity == null) return;

        //checks the tiles if they have the trait then do the relevant things
        if (Traits.HasFlag(TileTraits.DamagesEntity))
        {
            DamagingTileEffect(entity);
        }

        if (Traits.HasFlag(TileTraits.InstantKillsEntity))
        {
            entity.TakeDamage(entity.GetMaxHealth()); //insta kills so do max health dmg
        }
    }


    //function to check if tile has died
    public void TileDestroyed()
    {
        //check for trait if it is breakable first
        if (Traits.HasFlag(TileTraits.Breakable))
        {
            //check if tilehealth is valid first
            if (TileHealth <= 0) return;

            //lesser or equals to 0 then die
            if (CurrTileHealth <= 0)
            {
                Debug.Log("Tile died");
                //check if it is null then return
                if (Destroyedtile == null) return;

                GridLoader.Instance.SwitchTiles(this);
            }
        }
    }

    //public function to deal damage to tile
    public void TileTakeDamage(int Damage)
    {
        if (Traits.HasFlag(TileTraits.Breakable))
        {
            CurrTileHealth -= Damage;
            Debug.Log("tile taking damage, " + Damage + ", Health: " + CurrTileHealth);
            TileDestroyed();
        }
    }

    private void DamagingTileEffect(Entity entity)
    {
        entity.TakeDamage(DamageAmt);
    }
}
