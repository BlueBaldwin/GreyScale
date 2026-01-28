using UnityEngine;

#if UNITY_EDITOR || DEBUG_LOGS_ENABLED

public class DebugLogManager : MonoBehaviour
{
    public static DebugLogManager Instance { get; private set; }

    private DebugLogSettings _settings;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Load settings from Resources
        _settings = Resources.Load<DebugLogSettings>("Debug/DebugLogSettings");

        if (_settings == null)
        {
            Debug.LogWarning("[DebugLogManager] DebugLogSettings not found in Resources folder. Creating default settings.");
            _settings = ScriptableObject.CreateInstance<DebugLogSettings>();
            _settings.InitializeDefaults();
        }
    }

    public static void Log(string message, LogCategory category)
    {
#if UNITY_EDITOR || DEBUG_LOGS_ENABLED
        if (Instance != null && Instance._settings != null)
        {
            if (Instance._settings.IsCategoryEnabled(category))
            {
                string formattedMessage = FormatMessage(message, Instance._settings);
                Debug.Log(formattedMessage);
            }
        }
        else
        {
            // Fallback if DebugLogManager not initialized
            Debug.Log($"[{category}] {message}");
        }
#endif
    }

    public static void LogWarning(string message, LogCategory category)
    {
#if UNITY_EDITOR || DEBUG_LOGS_ENABLED
        if (Instance != null && Instance._settings != null)
        {
            if (Instance._settings.IsCategoryEnabled(category))
            {
                string formattedMessage = FormatMessage(message, Instance._settings);
                Debug.LogWarning(formattedMessage);
            }
        }
        else
        {
            // Fallback if DebugLogManager not initialized
            Debug.LogWarning($"[{category}] {message}");
        }
#endif
    }

    public static void LogError(string message, LogCategory category)
    {
#if UNITY_EDITOR || DEBUG_LOGS_ENABLED
        if (Instance != null && Instance._settings != null)
        {
            if (Instance._settings.IsCategoryEnabled(category))
            {
                string formattedMessage = FormatMessage(message, Instance._settings);
                Debug.LogError(formattedMessage);
            }
        }
        else
        {
            // Fallback if DebugLogManager not initialized
            Debug.LogError($"[{category}] {message}");
        }
#endif
    }

    public static bool IsCategoryEnabled(LogCategory category)
    {
        if (Instance != null && Instance._settings != null)
        {
            return Instance._settings.IsCategoryEnabled(category);
        }
        return true; // Default to enabled if not initialized
    }

    public static void SetCategoryEnabled(LogCategory category, bool enabled)
    {
        if (Instance != null && Instance._settings != null)
        {
            Instance._settings.SetCategoryEnabled(category, enabled);
        }
    }

    public static DebugLogSettings GetSettings()
    {
        return Instance?._settings;
    }

    private static string FormatMessage(string message, DebugLogSettings settings)
    {
        if (settings.ShowTimestamps)
        {
            string timestamp = System.DateTime.Now.ToString(settings.TimestampFormat);
            return $"[{timestamp}] {message}";
        }
        return message;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}

#endif
