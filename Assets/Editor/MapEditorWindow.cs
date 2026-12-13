using UnityEditor;
using UnityEngine;

public class MapEditorWindow : EditorWindow
{
    // Map dimensions
    private int mapWidth = 15;
    private int mapHeight = 15;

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

        // Generate button
        if (GUILayout.Button("Generate Grid"))
        {
            Debug.Log($"Generating map: {mapWidth} x {mapHeight}");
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
