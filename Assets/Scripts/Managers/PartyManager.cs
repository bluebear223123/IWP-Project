using UnityEngine;

public class PartyManager : MonoBehaviour
{
    //main manager for party clearing
    public static PartyManager Instance;

    public void Awake()
    {
        //create the instance
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
