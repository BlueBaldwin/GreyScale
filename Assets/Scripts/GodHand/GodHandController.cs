using UnityEngine;

namespace GodHand
{
    public class GodHandController : MonoBehaviour
    {
        [Header("Raycast Settings")]
        [SerializeField] private float raycastDistance = 100f;
        [SerializeField] private LayerMask grabbableLayer;

        [Header("Focus Settings")]
        [SerializeField] private float tapThreshold = 0.2f;
        
        public IGrabbable CurrentHoverTarget => _currentHoverTarget;
        public IGrabbable FocusedObject => _focusedObject;
        public GodHandState CurrentState => _currentState;
        
        private GodHandState _currentState;
        private IGrabbable _currentGrabbable;
        private IGrabbable _currentHoverTarget;
        private IGrabbable _focusedObject;
        private IGrabbable _mouseDownTarget;
        private Camera _mainCamera;
        private bool focusTriggered;
        private float _mouseDownTime;
        
        
        public event System.Action<IGrabbable> OnHoverEnter;
        public event System.Action<IGrabbable> OnHoverExit;
        public event System.Action<IGrabbable> OnObjectFocused;
        public event System.Action<IGrabbable> OnObjectUnfocused;

        private void Awake()
        {
            // Cache camera reference — Camera.main is expensive!
            _mainCamera = Camera.main;
            if (_mainCamera == null)
            {
                DebugLogManager.LogWarning("No main camera found!", LogCategory.GodHand);
            }
    
            // Auto-configure layer if not set in Inspector
            if (grabbableLayer == 0)
            {
                grabbableLayer = LayerMask.GetMask("Grabbable");
                DebugLogManager.Log("Auto-configured Grabbable layer mask", LogCategory.GodHand);
            }
        }
        
        private void Start()
        {
            _currentState = GodHandState.Idle;
            DebugLogManager.Log($"Initialized. Starting state: {_currentState}", LogCategory.GodHand);
        }

        private void Update()
        {
            if(_mainCamera == null || InputManager.Instance == null) return;
            
            UpdateRaycast();
            UpdateClickDetection();
        }

        private void UpdateClickDetection()
        {
            if (InputManager.Instance.IsGrabbing)
            {
                HandleGrabHold();
                return;
            }
            if (InputManager.Instance.ConsumeFocusCamera())
            {
                HandleCameraFocus(_currentHoverTarget);
                return;
            }

            if (!InputManager.Instance.ConsumeFocusObject()) return;
            HandleObjectFocus(_currentHoverTarget);
        }
        
        private void HandleObjectFocus(IGrabbable tappedObject)
        {
            // Always clear existing focus first
            if (_focusedObject != null)
            {
                _focusedObject.OnUnfocus();
                OnObjectUnfocused?.Invoke(_focusedObject);
                _focusedObject = null;
            }
    
            // Focus new object (if any)
            if (tappedObject != null)
            {
                _focusedObject = tappedObject;
                _focusedObject.OnFocus();
                OnObjectFocused?.Invoke(_focusedObject);
                TransitionTo(GodHandState.Focused);
                DebugLogManager.Log($"Focused on: {tappedObject.DisplayName}", LogCategory.GodHand);
            }
            else
            {
                // Tapped empty space — return to appropriate state
                if (_currentHoverTarget != null)
                {
                    _currentHoverTarget.OnHoverEnter();
                    TransitionTo(GodHandState.Hovering);
                }
                else
                {
                    TransitionTo(GodHandState.Idle);
                }
                DebugLogManager.Log("Focus cleared", LogCategory.GodHand);
            }
        }

        private void HandleCameraFocus(IGrabbable target)
        {
            if (target == null)
            {
                DebugLogManager.Log("Camera focus: No target under cursor", LogCategory.GodHand);
                return;
            }

            DebugLogManager.Log($"Camera focusing on: {target.DisplayName}", LogCategory.GodHand);

            // TODO: Implement camera movement/zoom to target
            // Example:
            // CameraController.Instance.FocusOn(target.GameObject.transform);

            // Also set object focus if not already focused
            if (_focusedObject != target)
            {
                HandleObjectFocus(target);
            }
        }
        
        private void HandleGrabHold()
        {
            if (_currentHoverTarget == null) return;

            float holdDuration = InputManager.Instance.GrabHoldDuration;
            DebugLogManager.Log($"Grabbing {_currentHoverTarget.DisplayName} (held {holdDuration:F2}s)", LogCategory.GodHand);

            // TODO: Implement in Chapter 3
            // TransitionTo(GodHandState.Grabbing);
        }
        
        private void UpdateRaycast()
        {
            Vector2 mousePosition = InputManager.Instance.MousePosition;
            
            Ray ray = _mainCamera.ScreenPointToRay(InputManager.Instance.MousePosition);

            IGrabbable newGrabbable = null;
            if(Physics.Raycast(ray, out RaycastHit hit, raycastDistance, grabbableLayer))
            {
                hit.collider.TryGetComponent<IGrabbable>(out newGrabbable);
            }

            if (newGrabbable != _currentHoverTarget)
            {
                HandleHoverChange(newGrabbable);
            }

        }
        
        private void HandleHoverChange(IGrabbable newTarget)
        {
            // Exit previous hover target (if not focused)
            if (_currentHoverTarget != null && _currentHoverTarget != _focusedObject)
            {
                _currentHoverTarget.OnHoverExit();
                OnHoverExit?.Invoke(_currentHoverTarget);
            }
    
            // Update current target
            _currentHoverTarget = newTarget;
    
            // Enter new hover target (if not already focused on it)
            if (_currentHoverTarget != null && _currentHoverTarget != _focusedObject)
            {
                _currentHoverTarget.OnHoverEnter();
                OnHoverEnter?.Invoke(_currentHoverTarget);
            }
    
            // Update state machine
            UpdateHoverState();
        }
        
        private void UpdateHoverState()
        {
            // Don't change state if focused — focus takes priority
            if (_currentState == GodHandState.Focused) return;
    
            if (_currentHoverTarget != null)
            {
                TransitionTo(GodHandState.Hovering);
            }
            else
            {
                TransitionTo(GodHandState.Idle);
            }
        }

        private void TransitionTo(GodHandState newState)
        {
            if (_currentState == newState) return;
            DebugLogManager.Log($"{_currentState} → {newState}", LogCategory.GodHand);
            _currentState = newState;
        }
    }
}