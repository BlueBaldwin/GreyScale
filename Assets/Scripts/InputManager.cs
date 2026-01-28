using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance {get; private set;}
    public Vector2 MousePosition => _mousePositionAction.ReadValue<Vector2>();
    public Vector2 MouseDelta => _mouseDeltaAction.ReadValue<Vector2>();
    
    public Vector2 MoveInput => _moveAction.ReadValue<Vector2>();
    public float ZoomInput => _zoomAction.ReadValue<float>();
    public bool IsDragging => _isDragging;
    public bool IsRotating => _isRotating;

    private InputSystem_Actions _inputActions;
    public bool FocusObjectTriggered => _focusObjectTriggered;
    public bool FocusCameraTriggered => _focusCameraTriggered;
    public bool IsGrabbing => _isGrabbing;
    public float GrabHoldDuration => _grabHoldDuration;
    
    private InputActionMap _gameplayMap;
    private InputActionMap _uiMap;
    private InputActionMap _buildMap;
    private InputActionMap _pauseMap;

    private InputAction _mousePositionAction;
    private InputAction _mouseDeltaAction;
    private InputAction _zoomAction;
    private InputAction _moveAction;
    private InputAction _focusObjectAction;
    private InputAction _focusCameraAction;
    private InputAction _grabObjectAction;
    
    private bool _isDragging;
    private bool _isRotating;
    private bool _focusObjectTriggered;
    private bool _focusCameraTriggered;
    private bool _isGrabbing;
    private float _grabHoldDuration;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            DebugLogManager.Log("Instance already exists, destroying duplicate", LogCategory.InputManager);
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        DebugLogManager.Log("Initialized singleton instance", LogCategory.InputManager);

        // Generate Input Actions
        _inputActions = new InputSystem_Actions();

        // Caching the actions
        _gameplayMap = _inputActions.Gameplay;

        _mousePositionAction = _inputActions.Gameplay.MousePosition;
        _mouseDeltaAction = _inputActions.Gameplay.MouseDelta;
        _zoomAction = _inputActions.Gameplay.Zoom;
        _moveAction = _inputActions.Gameplay.Move;
        _focusObjectAction = _inputActions.Gameplay.FocusObject;
        _focusCameraAction = _inputActions.Gameplay.FocusCamera;
        _grabObjectAction = _inputActions.Gameplay.GrabObject;
        DebugLogManager.Log($"Mouse Position: {_mousePositionAction.ReadValue<Vector2>()}", LogCategory.InputManager);

    }

    private void OnEnable()
    {
        DebugLogManager.Log("OnEnable - Setting up input callbacks", LogCategory.InputManager);
        // Starts the input actions
        EnableGameplayInput();

        _inputActions.Gameplay.DragToggle.started += ctx =>
        {
            _isDragging = true;
            DebugLogManager.Log("Dragging started", LogCategory.InputManager);
        };
        _inputActions.Gameplay.DragToggle.canceled += ctx =>
        {
            _isDragging = false;
            DebugLogManager.Log("Dragging ended", LogCategory.InputManager);
        };

        _inputActions.Gameplay.Rotate.started += ctx =>
        {
            _isRotating = true;
            DebugLogManager.Log("Rotation started", LogCategory.InputManager);
        };
        _inputActions.Gameplay.Rotate.canceled += ctx =>
        {
            _isRotating = false;
            DebugLogManager.Log("Rotation ended", LogCategory.InputManager);
        };

        _inputActions.Gameplay.FocusObject.performed += ctx =>
        {
            _focusObjectTriggered = true;
            DebugLogManager.Log("FocusObject triggered", LogCategory.InputManager);
        };
        
        // Focus Camera (double-click)
        _inputActions.Gameplay.FocusCamera.performed += ctx =>
        {
            _focusCameraTriggered = true;
            DebugLogManager.Log("FocusCamera triggered (double-click)", LogCategory.InputManager);
        };

        // Grab Object (hold)
        _inputActions.Gameplay.GrabObject.started += ctx =>
        {
            _grabHoldDuration = 0f;
            DebugLogManager.Log("GrabObject started (hold beginning)", LogCategory.InputManager);
        };

        _inputActions.Gameplay.GrabObject.performed += ctx =>
        {
            _isGrabbing = true;
            DebugLogManager.Log("GrabObject performed (hold threshold met)", LogCategory.InputManager);
        };

        _inputActions.Gameplay.GrabObject.canceled += ctx =>
        {
            _isGrabbing = false;
            _grabHoldDuration = 0f;
            DebugLogManager.Log("GrabObject canceled (released)", LogCategory.InputManager);
        };
    }

    private void LateUpdate()
    {
        // Update grab hold duration
        if (_isGrabbing)
        {
            _grabHoldDuration += Time.deltaTime;
        }

        // Safety reset: if we think we're grabbing but the button isn't pressed, reset
        if (_isGrabbing && !_grabObjectAction.IsPressed())
        {
            _isGrabbing = false;
            _grabHoldDuration = 0f;
            DebugLogManager.Log("GrabObject reset (button not pressed)", LogCategory.InputManager);
        }

        // Clear one-frame flags
        if (_focusObjectTriggered)
        {
            _focusObjectTriggered = false;
            DebugLogManager.Log("FocusObject flag cleared", LogCategory.InputManager);
        }

        if (_focusCameraTriggered)
        {
            _focusCameraTriggered = false;
            DebugLogManager.Log("FocusCamera flag cleared", LogCategory.InputManager);
        }
    }

    public void EnableGameplayInput()
    {
        DebugLogManager.Log("Switching to Gameplay input mode", LogCategory.InputManager);
        //_uiMap.Disable();
        // _buildMap.Disable();
        // _pauseMap.Disable();

        _gameplayMap.Enable();
    }

    public void EnableUIInput()
    {
        DebugLogManager.Log("Switching to UI input mode", LogCategory.InputManager);
        _gameplayMap.Disable();
        _buildMap.Disable();
        _pauseMap.Disable();

        _uiMap.Enable();
    }

    public void EnableBuildInput()
    {
        DebugLogManager.Log("Switching to Build input mode", LogCategory.InputManager);
        _gameplayMap.Disable();
        _uiMap.Disable();
        _pauseMap.Disable();

        _buildMap.Enable();
    }

    public void EnablePauseInput()
    {
        DebugLogManager.Log("Switching to Pause input mode", LogCategory.InputManager);
        _gameplayMap.Disable();
        _uiMap.Disable();
        _buildMap.Disable();

        _pauseMap.Enable();
    }
    
    public bool ConsumeFocusObject()
    {
        bool value = _focusObjectTriggered;
        _focusObjectTriggered = false;
        return value;
    }

    public bool ConsumeFocusCamera()
    {
        bool value = _focusCameraTriggered;
        _focusCameraTriggered = false;
        return value;
    }
    
    private void OnDestroy()
    {
        DebugLogManager.Log("Destroying InputManager", LogCategory.InputManager);
        if (Instance == this) { Instance = null; }
        _inputActions.Dispose();
    }
    
}