using UnityEngine;

public class GridLoader : MonoBehaviour
{
    //this is a manager class for all terrain things that can be used to make a map
    public GameObject[] terrainPrefabs;

    public GameObject GridParent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateGrid(10, 10);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //function to call to generate the grid
    public void GenerateGrid(int width, int height)
    {
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 position = new Vector3(x, 0, z);

                Instantiate(terrainPrefabs[0], position, Quaternion.identity, GridParent.transform);
            }
        }
    }
}
