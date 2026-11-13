using UnityEngine;
using TMPro;

public class EnemyHandler : MonoBehaviour
{
    public static EnemyHandler instance;

    public Enemy[] enemies;

    public TMP_Text healthText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //create an instance of the handler if one does not exist, else destroy this gameobject
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHealthUI();
    }

    //function to register an enemy under the handler
    public void RegisterEnemy(Enemy enemy)
    {
        //add the enemy to the list of enemies [temp]
        System.Array.Resize(ref enemies, enemies.Length + 1);
        enemies[enemies.Length - 1] = enemy;
    }


    //since theres only 1 enemy for now temp method for updating the health UI
    public void UpdateHealthUI()
    {
        if (enemies.Length > 0 && enemies[0] != null) {
            healthText.text = "Enemy Health: " + enemies[0].GetHealth().ToString();
        }
    }
}
