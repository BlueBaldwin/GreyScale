#if UNITY_EDITOR || DEBUG_LOGS_ENABLED

using UnityEngine;

public class RuntimeDebugUI : MonoBehaviour
{
    private bool _panelVisible = false;
    private DebugLogSettings _settings;
    private const float PanelWidth = 250f;
    private const float PanelHeight = 350f;
    private const float ToggleButtonSize = 30f;
    private const float Padding = 10f;

    private void Start()
    {
        _settings = DebugLogManager.GetSettings();
    }

    private void OnGUI()
    {
        if (_settings == null)
        {
            return;
        }

        // Toggle button (always visible in top-right corner)
        float toggleX = Screen.width - ToggleButtonSize - Padding;
        float toggleY = Padding;

        if (GUI.Button(new Rect(toggleX, toggleY, ToggleButtonSize, ToggleButtonSize), "≡", GetToggleButtonStyle()))
        {
            _panelVisible = !_panelVisible;
        }

        // Debug panel
        if (_panelVisible)
        {
            DrawDebugPanel();
        }
    }

    private void DrawDebugPanel()
    {
        float panelX = Screen.width - PanelWidth - Padding;
        float panelY = Padding + ToggleButtonSize + Padding;

        GUI.Box(new Rect(panelX, panelY, PanelWidth, PanelHeight), "", GetPanelStyle());

        GUILayout.BeginArea(new Rect(panelX + Padding, panelY + Padding, PanelWidth - (Padding * 2), PanelHeight - (Padding * 2)));

        GUILayout.Label("Debug Categories", GetHeaderStyle());
        GUILayout.Space(5f);

        var categoryStates = _settings.GetCategoryStates();
        foreach (var state in categoryStates)
        {
            bool newEnabled = GUILayout.Toggle(state.enabled, state.category.ToString(), GetToggleStyle());
            if (newEnabled != state.enabled)
            {
                state.enabled = newEnabled;
                DebugLogManager.SetCategoryEnabled(state.category, newEnabled);
            }
        }

        GUILayout.Space(10f);

        // Bulk actions
        if (GUILayout.Button("Enable All", GetButtonStyle()))
        {
            _settings.EnableAll();
            foreach (var state in categoryStates)
            {
                DebugLogManager.SetCategoryEnabled(state.category, true);
            }
        }

        if (GUILayout.Button("Disable All", GetButtonStyle()))
        {
            _settings.DisableAll();
            foreach (var state in categoryStates)
            {
                DebugLogManager.SetCategoryEnabled(state.category, false);
            }
        }

        GUILayout.Space(10f);

        if (GUILayout.Button("Close", GetButtonStyle()))
        {
            _panelVisible = false;
        }

        GUILayout.EndArea();
    }

    private GUIStyle GetToggleButtonStyle()
    {
        GUIStyle style = new GUIStyle(GUI.skin.button)
        {
            normal = { background = MakeTex(2, 2, new Color(0.2f, 0.2f, 0.2f, 0.9f)), textColor = Color.white },
            hover = { background = MakeTex(2, 2, new Color(0.3f, 0.3f, 0.3f, 0.9f)), textColor = Color.white },
            active = { background = MakeTex(2, 2, new Color(0.4f, 0.4f, 0.4f, 0.9f)), textColor = Color.white },
            fontSize = 16,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter
        };
        return style;
    }

    private GUIStyle GetPanelStyle()
    {
        GUIStyle style = new GUIStyle(GUI.skin.box)
        {
            normal = { background = MakeTex(2, 2, new Color(0, 0, 0, 0.9f)) }
        };
        return style;
    }

    private GUIStyle GetHeaderStyle()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            normal = { textColor = Color.white },
            fontSize = 12,
            fontStyle = FontStyle.Bold
        };
        return style;
    }

    private GUIStyle GetToggleStyle()
    {
        GUIStyle style = new GUIStyle(GUI.skin.toggle)
        {
            normal = { textColor = Color.white },
            onNormal = { textColor = Color.white },
            hover = { textColor = Color.white },
            onHover = { textColor = Color.white },
            active = { textColor = Color.white },
            onActive = { textColor = Color.white },
            fontSize = 11
        };
        return style;
    }

    private GUIStyle GetButtonStyle()
    {
        GUIStyle style = new GUIStyle(GUI.skin.button)
        {
            normal = { background = MakeTex(2, 2, new Color(0.2f, 0.2f, 0.2f, 0.9f)), textColor = Color.white },
            hover = { background = MakeTex(2, 2, new Color(0.3f, 0.3f, 0.3f, 0.9f)), textColor = Color.white },
            active = { background = MakeTex(2, 2, new Color(0.4f, 0.4f, 0.4f, 0.9f)), textColor = Color.white },
            fontSize = 10,
            padding = new RectOffset(5, 5, 3, 3)
        };
        return style;
    }

    private Texture2D MakeTex(int width, int height, Color color)
    {
        Color[] pix = new Color[width * height];
        for (int i = 0; i < pix.Length; i++)
        {
            pix[i] = color;
        }
        Texture2D result = new Texture2D(width, height, TextureFormat.RGBA32, false);
        result.SetPixels(pix);
        result.Apply();
        return result;
    }
}

#endif
