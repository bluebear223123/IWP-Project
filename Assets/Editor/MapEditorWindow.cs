using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class MapEditorWindow : EditorWindow
{
    // Map dimensions
    private int mapWidth = 15;
    private int mapHeight = 15;

    //for defualt tile and to save to which map data
    private TileType defualttile;
    private GameObject MapParent;
    private MapData mapdata;

    // All available tile types
    private List<TileType> availableTiles = new List<TileType>();

    // Dropdown selection
    private int selectedTileIndex = 0;

    // Tiles selected in the Scene View
    private List<GridTile> selectedTiles = new List<GridTile>();

    // Folder containing all TileType assets
    private const string tileFolder = "Assets/ScriptableObjects/Tiles";

    //for indicator of the selected tile
    private Dictionary<Renderer, MaterialPropertyBlock> originalBlocks = new Dictionary<Renderer, MaterialPropertyBlock>();

    //for having defualt settings and saving of the last settings for the tool
    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;

        mapWidth = EditorPrefs.GetInt("MapEditor_Width", 15);
        mapHeight = EditorPrefs.GetInt("MapEditor_Height", 15);

        string savedPath = EditorPrefs.GetString("MapEditor_DefaultTile", "");

        //load the tile types here
        LoadTileTypes();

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
        SceneView.duringSceneGui -= OnSceneGUI;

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

        //generation settings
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

                    gridTile.tileData = defualttile;
                }
            }
        }

        EditorGUILayout.Space(10);

        //painting settings
        GUILayout.Label("Tile Editing", EditorStyles.boldLabel);

        DrawTileDropdown();

        EditorGUILayout.LabelField("Selected Tiles", selectedTiles.Count.ToString());

        GUI.enabled = selectedTiles.Count > 0 && availableTiles.Count > 0;

        if (GUILayout.Button("Replace Selected Tiles"))
        {
            ReplaceSelectedTiles();
        }

        GUI.enabled = true;

        if (GUILayout.Button("Deselect All"))
        {
            foreach (GridTile tile in selectedTiles)
            {
                RestoreTileColor(tile);
            }

            selectedTiles.Clear();
            SceneView.RepaintAll();
            Repaint();
        }

        EditorGUILayout.Space(10);

        //clearing and saving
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

    //get the tile types 
    private void LoadTileTypes()
    {
        availableTiles.Clear();

        string[] guids = AssetDatabase.FindAssets(
            "t:TileType",
            new[] { tileFolder }
        );

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            TileType tile = AssetDatabase.LoadAssetAtPath<TileType>(path);

            if (tile != null)
            {
                availableTiles.Add(tile);
            }
        }

        availableTiles.Sort((a, b) =>
            string.Compare(a.tileName, b.tileName)
        );
    }

    //Create the drop down for showing the tile types
    private void DrawTileDropdown()
    {
        if (availableTiles.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "No TileType assets found. Check your tile folder path.",
                MessageType.Warning
            );

            return;
        }

        // Create dropdown names from the TileType assets
        string[] tileNames = availableTiles.ConvertAll(
            tile => tile.tileName
        ).ToArray();

        selectedTileIndex = Mathf.Clamp(
            selectedTileIndex,
            0,
            availableTiles.Count - 1
        );

        selectedTileIndex = EditorGUILayout.Popup(
            "Replacement Tile",
            selectedTileIndex,
            tileNames
        );
    }

    //for getting the clicks on screen
    private void OnSceneGUI(SceneView view)
    {
        Event e = Event.current;

        if (e.button != 0 || e.alt)
            return;

        if (e.type != EventType.MouseDown)
            return;

        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            GridTile gridTile = hit.collider.GetComponentInParent<GridTile>();

            if (gridTile != null)
            {
                // Ctrl + click adds/removes tiles
                if (e.control)
                {
                    if (selectedTiles.Contains(gridTile))
                    {
                        selectedTiles.Remove(gridTile);
                        RestoreTileColor(gridTile);
                    }
                    else
                    {
                        selectedTiles.Add(gridTile);
                        HighlightTile(gridTile);
                    }
                }
                else
                {
                    foreach (GridTile tile in selectedTiles)
                    {
                        RestoreTileColor(tile);
                    }

                    // Normal click selects only one tile
                    selectedTiles.Clear();
                    selectedTiles.Add(gridTile);
                    HighlightTile(gridTile);
                }

                e.Use();

                view.Repaint();
                Repaint();
            }
        }
    }

    //for replacing tiles with a new prefab
    private void ReplaceSelectedTiles()
    {
        if (availableTiles.Count == 0)
            return;

        TileType replacementType = availableTiles[selectedTileIndex];

        if (replacementType == null || replacementType.tilePrefab == null)
            return;

        // Copy the selection because the original objects will be destroyed
        List<GridTile> tilesToReplace = new List<GridTile>(selectedTiles);

        // Clear selection before replacing
        selectedTiles.Clear();

        foreach (GridTile tile in tilesToReplace)
        {
            if (tile == null)
                continue;

            ReplaceTile(tile, replacementType);
        }

        SceneView.RepaintAll();
        Repaint();
    }

    //for replacing tiles with a new prefab
    private void ReplaceTile(GridTile oldTile, TileType newType)
    {
        if (oldTile == null || newType == null || newType.tilePrefab == null)
            return;

        Vector2Int gridPosition = oldTile.gridPosition;
        Vector3 worldPosition = oldTile.transform.position;
        Quaternion rotation = oldTile.transform.rotation;
        Transform parent = oldTile.transform.parent;

        // Create replacement prefab
        GameObject newTile = (GameObject)PrefabUtility.InstantiatePrefab(
            newType.tilePrefab,
            parent
        );

        Undo.RegisterCreatedObjectUndo(newTile, "Replace Tile");

        newTile.transform.position = worldPosition;
        newTile.transform.rotation = rotation;

        GridTile gridTile = newTile.GetComponent<GridTile>();

        if (gridTile == null)
        {
            Undo.DestroyObjectImmediate(newTile);
            Debug.LogError("New tile prefab does not have a GridTile component!");
            return;
        }

        gridTile.gridPosition = gridPosition;
        gridTile.tileData = newType;

        // Remove old tile with Undo support
        Undo.DestroyObjectImmediate(oldTile.gameObject);
    }

    //highlights and indicators for the tiles
    private void HighlightTile(GridTile tile)
    {
        if (tile == null)
            return;

        Renderer[] renderers = tile.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null)
                continue;

            // Only save the original properties once
            if (!originalBlocks.ContainsKey(renderer))
            {
                MaterialPropertyBlock originalBlock = new MaterialPropertyBlock();

                renderer.GetPropertyBlock(originalBlock);

                originalBlocks.Add(renderer, originalBlock);
            }

            // Get the current properties
            MaterialPropertyBlock block = new MaterialPropertyBlock();

            renderer.GetPropertyBlock(block);

            // Apply the highlight colour
            block.SetColor("_BaseColor", Color.yellow);
            block.SetColor("_Color", Color.yellow);

            renderer.SetPropertyBlock(block);
        }
    }

    private void RestoreTileColor(GridTile tile)
    {
        if (tile == null)
            return;

        Renderer[] renderers = tile.GetComponentsInChildren<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null)
                continue;

            // Restore the original properties
            if (originalBlocks.TryGetValue(renderer, out MaterialPropertyBlock originalBlock))
            {
                renderer.SetPropertyBlock(originalBlock);

                originalBlocks.Remove(renderer);
            }
        }
    }
}
