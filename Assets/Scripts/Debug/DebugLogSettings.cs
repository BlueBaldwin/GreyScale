using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DebugLogSettings", menuName = "Debug/Log Settings")]
public class DebugLogSettings : ScriptableObject
{
    [System.Serializable]
    public class CategoryState
    {
        public LogCategory category;
        public bool enabled;

        public CategoryState(LogCategory category, bool enabled)
        {
            this.category = category;
            this.enabled = enabled;
        }
    }

    [SerializeField] private List<CategoryState> categoryStates = new List<CategoryState>();
    [SerializeField] private bool showTimestamps = false;
    [SerializeField] private string timestampFormat = "HH:mm:ss.fff";

    public bool ShowTimestamps => showTimestamps;
    public string TimestampFormat => timestampFormat;

    private void OnEnable()
    {
        if (categoryStates.Count == 0)
        {
            InitializeDefaults();
        }
    }

    public void InitializeDefaults()
    {
        categoryStates.Clear();

        // Default: InputManager, GodCamera, GodHand enabled; others disabled
        categoryStates.Add(new CategoryState(LogCategory.InputManager, true));
        categoryStates.Add(new CategoryState(LogCategory.GodCamera, true));
        categoryStates.Add(new CategoryState(LogCategory.GodHand, true));
        categoryStates.Add(new CategoryState(LogCategory.Selection, false));
        categoryStates.Add(new CategoryState(LogCategory.Building, false));
        categoryStates.Add(new CategoryState(LogCategory.UI, false));
        categoryStates.Add(new CategoryState(LogCategory.Physics, false));
        categoryStates.Add(new CategoryState(LogCategory.Audio, false));
        categoryStates.Add(new CategoryState(LogCategory.All, false));
    }

    public bool IsCategoryEnabled(LogCategory category)
    {
        var state = categoryStates.Find(cs => cs.category == category);
        return state != null && state.enabled;
    }

    public void SetCategoryEnabled(LogCategory category, bool enabled)
    {
        var state = categoryStates.Find(cs => cs.category == category);
        if (state != null)
        {
            state.enabled = enabled;
        }
    }

    public void SetShowTimestamps(bool show)
    {
        showTimestamps = show;
    }

    public void SetTimestampFormat(string format)
    {
        timestampFormat = format;
    }

    public List<CategoryState> GetCategoryStates()
    {
        return categoryStates;
    }

    public void EnableAll()
    {
        foreach (var state in categoryStates)
        {
            state.enabled = true;
        }
    }

    public void DisableAll()
    {
        foreach (var state in categoryStates)
        {
            state.enabled = false;
        }
    }
}
