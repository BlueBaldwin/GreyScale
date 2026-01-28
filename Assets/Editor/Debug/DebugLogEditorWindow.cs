#if UNITY_EDITOR

using UnityEditor;
using UnityEngine;

public class DebugLogEditorWindow : EditorWindow
{
    private DebugLogSettings _settings;
    private Vector2 _scrollPosition;

    [MenuItem("Window/Debug Log Manager")]
    public static void ShowWindow()
    {
        GetWindow<DebugLogEditorWindow>("Debug Log Manager");
    }

    private void OnGUI()
    {
        LoadSettings();

        if (_settings == null)
        {
            EditorGUILayout.HelpBox("Debug Log Settings not found. Creating default settings...", MessageType.Warning);
            if (GUILayout.Button("Create Settings"))
            {
                CreateDefaultSettings();
            }
            return;
        }

        GUILayout.Label("Debug Log Manager", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        // Category toggles section
        GUILayout.Label("Categories", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition, GUILayout.Height(200));

        var categoryStates = _settings.GetCategoryStates();
        foreach (var state in categoryStates)
        {
            EditorGUI.BeginChangeCheck();
            state.enabled = EditorGUILayout.Toggle($"{state.category}", state.enabled);
            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(_settings);
            }
        }

        EditorGUILayout.EndScrollView();
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space();

        // Bulk actions
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Enable All", GUILayout.Height(30)))
        {
            _settings.EnableAll();
            EditorUtility.SetDirty(_settings);
        }
        if (GUILayout.Button("Disable All", GUILayout.Height(30)))
        {
            _settings.DisableAll();
            EditorUtility.SetDirty(_settings);
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();

        // Settings section
        GUILayout.Label("Settings", EditorStyles.boldLabel);
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);

        EditorGUI.BeginChangeCheck();
        bool showTimestamps = EditorGUILayout.Toggle("Show Timestamps", _settings.ShowTimestamps);
        if (EditorGUI.EndChangeCheck())
        {
            _settings.SetShowTimestamps(showTimestamps);
            EditorUtility.SetDirty(_settings);
        }

        EditorGUI.BeginChangeCheck();
        string timestampFormat = EditorGUILayout.TextField("Timestamp Format", _settings.TimestampFormat);
        if (EditorGUI.EndChangeCheck())
        {
            _settings.SetTimestampFormat(timestampFormat);
            EditorUtility.SetDirty(_settings);
        }

        EditorGUILayout.EndVertical();

        EditorGUILayout.Space();

        // Apply and Revert buttons
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Apply Settings", GUILayout.Height(30)))
        {
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("Success", "Debug Log Settings saved!", "OK");
        }
        if (GUILayout.Button("Revert", GUILayout.Height(30)))
        {
            LoadSettings();
            EditorUtility.DisplayDialog("Reverted", "Settings reverted to last saved state.", "OK");
        }
        EditorGUILayout.EndHorizontal();
    }

    private void LoadSettings()
    {
        if (_settings == null)
        {
            _settings = Resources.Load<DebugLogSettings>("Debug/DebugLogSettings");
        }
    }

    private void CreateDefaultSettings()
    {
        // Create the Resources folder if it doesn't exist
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }

        // Create Debug subfolder
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Debug"))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "Debug");
        }

        _settings = ScriptableObject.CreateInstance<DebugLogSettings>();
        _settings.InitializeDefaults();

        AssetDatabase.CreateAsset(_settings, "Assets/Resources/Debug/DebugLogSettings.asset");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Created", "Debug Log Settings created at Assets/Resources/Debug/DebugLogSettings.asset", "OK");
    }
}

#endif
