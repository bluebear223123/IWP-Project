using UnityEditor;
using UnityEngine;

public class MapEditorWindow : EditorWindow
{
    // Map dimensions
    private int mapWidth = 15;
    private int mapHeight = 15;

    //for defualt tile and to save to which map data
    private TileType defualttile;
    private GameObject MapParent;
    private MapData mapdata;

    // Add menu option to open the editor
    [MenuItem("Tools/Map Editor")]
    public static void ShowWindow()
    {
        GetWindow<MapEditorWindow>("Map Editor");
    }

    // Draw the editor interface
    private void OnGUI()
    {
        GUILayout.Label("Map Editor", EditorStyles.boldLabel);

        EditorGUILayout.Space(10);

        // Map settings
        GUILayout.Label("Map Settings", EditorStyles.boldLabel);

        mapWidth = EditorGUILayout.IntField("Map Width", mapWidth);
        mapHeight = EditorGUILayout.IntField("Map Height", mapHeight);

        EditorGUILayout.Space(10);

        GUILayout.Label("Map gen settings", EditorStyles.boldLabel);

        defualttile = (TileType)EditorGUILayout.ObjectField("Default Tile",defualttile,typeof(TileType),false);
        MapParent = (GameObject)EditorGUILayout.ObjectField("Parent for generating", MapParent, typeof(GameObject), true);
        mapdata = (MapData)EditorGUILayout.ObjectField("Save map", mapdata, typeof(MapData), false);

        EditorGUILayout.Space(10);

        // Generate button
        if (GUILayout.Button("Generate Grid"))
        {
            Debug.Log($"Generating map: {mapWidth} x {mapHeight}");

            for (int x = 0; x < mapWidth; x++)
            {
                for (int z = 0; z < mapHeight; z++)
                {
                    Vector3 position = new Vector3(x, 0, z);

                    GameObject newTile = Instantiate(defualttile.tilePrefab, position, Quaternion.identity, MapParent.transform);

                    GridTile gridTile = newTile.GetComponent<GridTile>();
                    gridTile.gridPosition = new Vector2Int(x, z);
                }
            }
        }

        EditorGUILayout.Space(5);

        if (GUILayout.Button("Clear Grid"))
        {
            Debug.Log("Clearing map");
        }

        if (GUILayout.Button("Save Map"))
        {
            Debug.Log("Saving map");
        }
    }
}
