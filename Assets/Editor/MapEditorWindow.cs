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

    //for showing the selected tile when changing tiles
    private TileType selectedTile;

    //for having defualt settings and saving of the last settings for the tool
    private void OnEnable()
    {
        mapWidth = EditorPrefs.GetInt("MapEditor_Width", 15);
        mapHeight = EditorPrefs.GetInt("MapEditor_Height", 15);

        string savedPath = EditorPrefs.GetString("MapEditor_DefaultTile", "");

        if (!string.IsNullOrEmpty(savedPath))
        {
            defualttile = AssetDatabase.LoadAssetAtPath<TileType>(savedPath);
        }

        if (MapParent == null)
        {
            MapParent = GameObject.Find("MapEditor");
        }
    }
    private void OnDisable()
    {
        EditorPrefs.SetInt("MapEditor_Width", mapWidth);
        EditorPrefs.SetInt("MapEditor_Height", mapHeight);

        if (defualttile != null)
        {
            string path = AssetDatabase.GetAssetPath(defualttile);
            EditorPrefs.SetString("MapEditor_DefaultTile", path);
        }
    }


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
            //check if its null to prevent breaks
            if (MapParent == null || defualttile == null)
            {
                Debug.Log("failed map generation as MapParent or defualttile is null");
                return;
            }

            //clear the grid first before generating a new one
            while (MapParent.transform.childCount > 0)
            {
                DestroyImmediate(MapParent.transform.GetChild(0).gameObject);
            }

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

            if (MapParent == null)
            {
                Debug.Log("MapParent is null, please ensure that it is not null");
                return;
            }

            while (MapParent.transform.childCount > 0)
            {
                DestroyImmediate(MapParent.transform.GetChild(0).gameObject);
            }
        }

        if (GUILayout.Button("Save Map"))
        {
            //check if nothing is null first
            if (MapParent == null)
            {
                Debug.LogError("Map Parent has not been assigned!");
                return;
            }

            if (mapdata == null)
            {
                Debug.LogError("No MapData asset has been assigned!");
                return;
            }

            //save the width and height first
            mapdata.width = mapWidth;
            mapdata.height = mapHeight;

            //clear the tiles that is saved
            mapdata.tiles.Clear();

            //getting all the tiles to save
            GridTile[] gridTiles = MapParent.GetComponentsInChildren<GridTile>();

            foreach (GridTile gridTile in gridTiles)
            {
                //skip the defualt tile as they are treated as air tiles
                if (gridTile.tileData == defualttile)
                    continue;

                MapCellData tileData = new MapCellData();

                tileData.gridPosition = gridTile.gridPosition;
                tileData.tileData = gridTile.tileData;

                mapdata.tiles.Add(tileData);
            }

            //save changes to the ScriptableObject asset
            EditorUtility.SetDirty(mapdata);
            AssetDatabase.SaveAssets();

            Debug.Log($"Map saved! Total tiles: {mapdata.tiles.Count}");

        }
    }
}
