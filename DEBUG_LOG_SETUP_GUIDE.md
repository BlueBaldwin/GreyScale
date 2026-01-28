# Debug Log Manager - Setup & Usage Guide

## Implementation Complete ✓

The Debug Log Manager MVP has been fully implemented with all components in place.

### Files Created (8 files)
1. **Assets/Scripts/LogCategory.cs** - Enum defining all log categories
2. **Assets/Scripts/DebugLogSettings.cs** - ScriptableObject for storing category states
3. **Assets/Scripts/DebugLogManager.cs** - Core singleton manager (CRITICAL)
4. **Assets/Scripts/RuntimeDebugUI.cs** - In-game debug panel
5. **Assets/Editor/DebugLogEditorWindow.cs** - Editor window for category control
6. **Assets/Editor/DebugManagerSetup.cs** - Helper script for scene setup
7. **Assets/Resources/DebugLogSettings.asset** - Settings instance (pre-created)
8. **Assets/Prefabs/** - Folder created (ready for prefabs)

### Files Modified (3 files)
1. **Assets/Scripts/InputManager.cs** - 14 Debug.Log calls migrated ✓
2. **Assets/Scripts/GodCameraController.cs** - 8 Debug.Log calls migrated ✓
3. **Assets/Scripts/GodHand/GodHandController.cs** - 2 Debug.Log calls migrated ✓

**Total: 24 Debug.Log calls successfully migrated to DebugLogManager**

---

## Setup Instructions

### Step 1: Verify DebugLogSettings Asset

The `Assets/Resources/DebugLogSettings.asset` has been pre-created with default settings:
- ✓ InputManager: **Enabled**
- ✓ GodCamera: **Enabled**
- ✓ GodHand: **Enabled**
- ✗ Selection, Building, UI, Physics, Audio: **Disabled**

**Action:** Open Unity and verify the asset exists in the Resources folder.

### Step 2: Create DebugManager in Your Starting Scene

Choose one of these two options:

#### Option A: Use the Setup Menu (Recommended)
1. In Unity, go to **Window > Debug > Setup Debug Manager**
2. This will create a GameObject with both components attached
3. The GameObject will automatically persist across scene loads

#### Option B: Manual Setup
1. Create a new GameObject in your starting scene named "DebugManager"
2. Add the **DebugLogManager** component
3. Add the **RuntimeDebugUI** component
4. Both components handle DontDestroyOnLoad automatically

### Step 3: (Optional) Create a Prefab for Reuse

To reuse the DebugManager across scenes:
1. Follow Step 2 to create the GameObject
2. Drag it into **Assets/Prefabs/** folder
3. Name it **DebugManager.prefab**
4. Now you can instantiate it in any scene

---

## Usage Guide

### Editor Window

**Access:** Window > Debug Log Manager

Features:
- **Category Toggles**: Enable/disable each category individually
- **Bulk Actions**: Enable All / Disable All buttons
- **Settings**: Control timestamp display and format
- **Persistence**: Settings auto-save and persist between Unity sessions

### Runtime Debug Panel

In Play Mode:
- **Toggle Button**: Small button in top-right corner (≡) opens/closes the panel
- **Category Checkboxes**: Real-time toggle of categories while playing
- **Bulk Actions**: Enable All / Disable All buttons
- **Black & White Theme**: Minimal aesthetic matching game style

### Logging API

```csharp
// Basic logging (only logs if category is enabled)
DebugLogManager.Log("Message here", LogCategory.InputManager);

// Warning level
DebugLogManager.LogWarning("Warning message", LogCategory.GodCamera);

// Error level
DebugLogManager.LogError("Error message", LogCategory.GodHand);

// Check if category is enabled
if (DebugLogManager.IsCategoryEnabled(LogCategory.InputManager))
{
    // Do something
}

// Control categories at runtime
DebugLogManager.SetCategoryEnabled(LogCategory.GodCamera, false);
```

---

## Features

### ✓ Category-Based Filtering
- 9 pre-defined categories (InputManager, GodCamera, GodHand, Selection, Building, UI, Physics, Audio, All)
- Each category can be toggled independently
- Easy to add new categories in LogCategory enum

### ✓ Editor Window Control
- Window menu integration
- Visual toggles for each category
- Bulk enable/disable all
- Timestamp settings
- Auto-saves settings

### ✓ Runtime Debug UI
- In-game debug panel (top-right corner)
- Category toggles during gameplay
- Collapse/expand functionality
- Black and white theme (game aesthetic)

### ✓ Settings Persistence
- ScriptableObject-based settings
- Survives Unity restarts
- Team-shareable (version-controlled)
- Default values pre-configured

### ✓ Conditional Compilation
- Code stripped from release builds (#if UNITY_EDITOR || DEBUG_LOGS_ENABLED)
- Zero performance impact in production
- Can be re-enabled via Player Settings DEBUG_LOGS_ENABLED define

### ✓ Migration Complete
- All 24 existing Debug.Log calls converted
- No more manual log filtering by searching
- Centralized category management

---

## Testing Checklist

Use these tests to verify the system works correctly:

### Test 1: Category Filtering
- [ ] Open Window > Debug Log Manager
- [ ] Disable "InputManager" category
- [ ] Enter Play Mode
- [ ] Verify no InputManager logs appear in Console
- [ ] Enable "InputManager" in runtime UI
- [ ] Verify InputManager logs now appear

### Test 2: Settings Persistence
- [ ] Configure categories in editor window (enable only GodCamera)
- [ ] Close and reopen the editor window
- [ ] Verify settings are preserved
- [ ] Close Unity completely
- [ ] Reopen project and open Debug Log Manager
- [ ] Verify settings still saved

### Test 3: Runtime UI
- [ ] Enter Play Mode
- [ ] Verify toggle button (≡) appears in top-right corner
- [ ] Click button to open debug panel
- [ ] Toggle category checkboxes
- [ ] Verify logs immediately filter in Console
- [ ] Click "Disable All"
- [ ] Verify all logs stop appearing

### Test 4: Migration Verification
- [ ] Open Console and enter Play Mode
- [ ] Trigger InputManager events (move, rotate, drag)
- [ ] Trigger GodCamera events (pan, zoom, rotate)
- [ ] Trigger GodHand events (state transitions)
- [ ] Verify all logs appear correctly in Console
- [ ] Toggle each category and verify filtering works

### Test 5: Build Stripping (Optional)
- [ ] Create a Development Build
- [ ] Search build output for "Debug.Log" strings in code
- [ ] Verify conditional compilation works as expected

---

## Troubleshooting

### Issue: "DebugLogSettings not found in Resources folder"
**Solution:**
1. Go to **Assets/Editor/DebugLogEditorWindow.cs**
2. Click the "Create Settings" button in the editor window
3. Or use **Assets > Create > Debug > Create DebugLogSettings**

### Issue: DebugManager not persisting across scenes
**Solution:**
1. Ensure DebugManager is created with both components attached
2. Verify DontDestroyOnLoad is set in the Awake method
3. Check that no other scripts are destroying the GameObject

### Issue: Runtime UI not showing
**Solution:**
1. Ensure RuntimeDebugUI component is attached to DebugManager
2. Verify you're in Play Mode (OnGUI only works in play/editor)
3. Check that the toggle button isn't off-screen

### Issue: Logs not filtering
**Solution:**
1. Verify DebugLogManager instance exists in scene
2. Check that categories are toggled in editor window
3. Ensure you're using `DebugLogManager.Log()` not `Debug.Log()`
4. Check Player Settings for DEBUG_LOGS_ENABLED define (if in build)

---

## Future Enhancements (Post-MVP)

- Color coding per category (grayscale palette)
- Log level filtering (Verbose/Info/Warning/Error)
- Log history window with search
- Export logs to file
- Log aggregation (group repeated messages)
- Performance metrics tracking

---

## Architecture Notes

### Singleton Pattern
DebugLogManager follows the same singleton pattern as InputManager:
- Static `Instance` property
- DontDestroyOnLoad in Awake
- Prevents duplicate instances

### Settings Management
DebugLogSettings is a ScriptableObject that:
- Persists between sessions
- Can be version-controlled (team shared)
- Loaded from Resources folder at runtime
- Has built-in default initialization

### Conditional Compilation
Logging code is wrapped with:
```csharp
#if UNITY_EDITOR || DEBUG_LOGS_ENABLED
// Logging code here
#endif
```

This ensures:
- Always enabled in Editor
- Stripped from Release builds (unless DEBUG_LOGS_ENABLED defined)
- Zero performance impact when disabled
- Development builds can enable logs

---

## Migration Details

### Category Assignments

| Category | Files | Count |
|----------|-------|-------|
| InputManager | InputManager.cs | 14 |
| GodCamera | GodCameraController.cs | 8 |
| GodHand | GodHandController.cs | 2 |
| **TOTAL** | **3 files** | **24 calls** |

All calls have been verified as migrated.

---

## Performance Impact

- **Disabled Categories**: Zero cost (early return)
- **Enabled Categories**: Minimal cost (single dictionary lookup + Debug.Log)
- **Runtime UI**: Only runs in editor/play mode
- **Settings Load**: Single load at manager initialization

No performance concerns for production builds.

---

Generated implementation based on the Debug Log Manager plan.
For questions or issues, check the troubleshooting section above.
