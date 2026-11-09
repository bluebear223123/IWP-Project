using UnityEngine;

public class Enemy : MonoBehaviour
{
    //reference to the enemy stats scriptable object
    public EnemyStats enemyStats;

    public int health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //set the health of the enemy to be max 
        health = enemyStats.maxhealth;

        //look for the handler and register this enemy under the handler
        EnemyHandler handler = EnemyHandler.instance;

        if (handler != null)
        {
            handler.RegisterEnemy(this);
        }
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
        //destroy the enemy gameobject
        Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
