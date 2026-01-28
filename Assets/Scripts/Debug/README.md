# Debug Log Manager

A category-based debug logging system for Unity with editor controls and runtime UI.

## Quick Start

### 1. Initial Setup
1. In Unity, go to **Window > Debug > Setup Debug Manager**
2. This creates a `DebugManager` GameObject with all required components
3. The manager persists across scenes automatically

### 2. Configure Categories
- Open **Window > Debug Log Manager** to access the editor window
- Toggle categories on/off individually
- Use **Enable All** / **Disable All** for bulk operations
- Settings auto-save and persist between sessions

### 3. Use in Play Mode
- Look for the **≡** button in the top-right corner
- Click to open the debug panel
- Toggle categories while playing
- Click **Close** to hide the panel

## File Structure

```
Assets/Scripts/Debug/
├── LogCategory.cs          # Enum of all log categories
├── DebugLogSettings.cs     # ScriptableObject settings storage
├── DebugLogManager.cs      # Core singleton manager (CRITICAL)
└── RuntimeDebugUI.cs       # In-game debug panel

Assets/Editor/Debug/
├── DebugLogEditorWindow.cs # Editor window UI
└── DebugManagerSetup.cs    # Scene setup helpers

Assets/Resources/Debug/
└── DebugLogSettings.asset  # Settings instance
```

## API Usage

### Basic Logging

```csharp
// Log messages (only appears if category enabled)
DebugLogManager.Log("Message", LogCategory.InputManager);
DebugLogManager.LogWarning("Warning", LogCategory.GodCamera);
DebugLogManager.LogError("Error", LogCategory.GodHand);

// Check if category enabled
if (DebugLogManager.IsCategoryEnabled(LogCategory.InputManager))
{
    // Do something
}

// Control at runtime
DebugLogManager.SetCategoryEnabled(LogCategory.GodCamera, false);
```

## Categories

| Category | Purpose |
|----------|---------|
| InputManager | Input system events |
| GodCamera | Camera movement and controls |
| GodHand | Hand controller state |
| Selection | Selection system |
| Building | Building system |
| UI | UI events |
| Physics | Physics interactions |
| Audio | Audio events |
| All | Catch-all category |

## Features

✓ **Category-based filtering** - Toggle individual categories
✓ **Editor window** - Manage categories and settings
✓ **Runtime UI** - Debug panel during gameplay
✓ **Settings persistence** - Survives Unity restarts
✓ **Conditional compilation** - Zero overhead in release builds
✓ **Singleton pattern** - Follows InputManager architecture

## Configuration

### Timestamp Settings
In the editor window, enable **Show Timestamps** and set the format:
- Default: `HH:mm:ss.fff` (hours:minutes:seconds.milliseconds)
- Examples: `HH:mm:ss`, `yyyy-MM-dd HH:mm`

### Custom Categories
To add a new category:
1. Edit `LogCategory.cs` - add new enum value
2. Edit `DebugLogSettings.cs` - add to `InitializeDefaults()`
3. Use in code: `DebugLogManager.Log("...", LogCategory.YourCategory)`

## Performance

- **Disabled categories**: Zero cost (early return)
- **Enabled categories**: Minimal cost (dictionary lookup + Debug.Log)
- **Release builds**: Completely stripped via conditional compilation

## Troubleshooting

### Settings not loading
- Verify `Assets/Resources/Debug/DebugLogSettings.asset` exists
- Try recreating: **Assets > Create > Debug > Create DebugLogSettings**

### Runtime UI not showing
- Ensure you're in Play Mode
- Check that RuntimeDebugUI component is on DebugManager GameObject
- Verify it's not off-screen (top-right corner)

### Logs not filtering
- Open editor window and verify category is enabled
- Check that you're using `DebugLogManager.Log()` not `Debug.Log()`
- In builds, ensure DEBUG_LOGS_ENABLED is not defined (to strip logs)

## Editor Menu Options

**Window > Debug Log Manager**
- Opens the category management window

**Window > Debug > Setup Debug Manager**
- Creates DebugManager GameObject in current scene

**Assets > Create > Debug > Create DebugLogSettings**
- Creates a new settings asset (if missing)

## Build Stripping

Debug logs are conditionally compiled:
```csharp
#if UNITY_EDITOR || DEBUG_LOGS_ENABLED
// Logging code
#endif
```

- **Editor**: Always enabled
- **Development builds**: Enabled (unless stripped)
- **Release builds**: Stripped (zero overhead)
- **Custom builds**: Define `DEBUG_LOGS_ENABLED` in Player Settings to enable

## Migration from Debug.Log

Replace old-style logs:
```csharp
// Old
Debug.Log("[InputManager] Message");

// New
DebugLogManager.Log("Message", LogCategory.InputManager);
```

Benefits:
- Centralized filtering
- No more manual searching
- Better performance control
- Persistent settings

## Future Enhancements

- Color-coded categories
- Log history window
- Log file export
- Log aggregation
- Performance metrics

---

For issues or questions, refer to the main setup guide at the project root.
