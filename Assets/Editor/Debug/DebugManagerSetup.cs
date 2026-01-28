#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugManagerSetup : EditorWindow
{
    [MenuItem("Window/Debug/Setup Debug Manager")]
    public static void SetupDebugManagerInScene()
    {
        // Check if DebugManager already exists in the scene
        DebugLogManager existingManager = FindObjectOfType<DebugLogManager>();
        if (existingManager != null)
        {
            EditorUtility.DisplayDialog("Already Exists", "DebugManager already exists in this scene.", "OK");
            return;
        }

        // Create DebugManager GameObject
        GameObject debugManagerGO = new GameObject("DebugManager");
        debugManagerGO.AddComponent<DebugLogManager>();
        debugManagerGO.AddComponent<RuntimeDebugUI>();

        // Mark as DontDestroyOnLoad (this will be saved in the scene)
        EditorSceneManager.MoveGameObjectToScene(debugManagerGO, SceneManager.GetActiveScene());

        EditorUtility.DisplayDialog("Success", "DebugManager created in scene with DebugLogManager and RuntimeDebugUI components!", "OK");
    }

    [MenuItem("Assets/Create/Debug/Create DebugLogSettings")]
    public static void CreateDebugLogSettingsAsset()
    {
        // Ensure Resources folder exists
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        {
            AssetDatabase.CreateFolder("Assets", "Resources");
        }

        // Create Debug subfolder
        if (!AssetDatabase.IsValidFolder("Assets/Resources/Debug"))
        {
            AssetDatabase.CreateFolder("Assets/Resources", "Debug");
        }

        // Create the settings asset
        DebugLogSettings settings = ScriptableObject.CreateInstance<DebugLogSettings>();
        settings.InitializeDefaults();

        string path = "Assets/Resources/Debug/DebugLogSettings.asset";
        if (AssetDatabase.LoadAssetAtPath<DebugLogSettings>(path) != null)
        {
            EditorUtility.DisplayDialog("Already Exists", "DebugLogSettings already exists at Assets/Resources/Debug/DebugLogSettings.asset", "OK");
            return;
        }

        AssetDatabase.CreateAsset(settings, path);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Success", "DebugLogSettings created at Assets/Resources/Debug/DebugLogSettings.asset", "OK");
        EditorGUIUtility.PingObject(settings);
    }
}

#endif
