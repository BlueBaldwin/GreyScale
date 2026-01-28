using UnityEngine;
public class GodCameraController : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private Transform cameraRig;
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private Transform cameraTransform;

    [Header("Edge Panning")]
    [SerializeField] private float edgePanSpeed = 20f;
    [SerializeField] private float edgeMargin = 20f;

    [Header("Drag Panning")]
    [SerializeField] private float dragSensitivity  = 0.5f;

    [Header("Zoom")]
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float minZoom = 5f;
    [SerializeField] private float maxZoom = 50f;
    
    [Header("Dynamic Zoom Pitch")]
    [SerializeField] private float dynamicZoomPitchClose = 30f;
    [SerializeField] private float dynamicZoomPitchFar = 70f;

    [Header("Smoothing")]
    [SerializeField] private float movementSmoothing;

    [Header("Bounds")]
    [SerializeField] private bool useBounds;
    [SerializeField] private Vector2 boundsMin = new Vector2(-100, -100);
    [SerializeField] private Vector2 boundsMax = new Vector2(100, 100);
    
    private Vector3 _targetPosition;
    private float _targetZoom;
    private float _targetRotation;
    void Start()
    {
        _targetPosition = cameraRig.position;
        _targetZoom = Mathf.Abs(cameraTransform.localPosition.z);
        _targetRotation = cameraPivot.eulerAngles.y;
        DebugLogManager.Log($"Initialized - Position: {_targetPosition}, Zoom: {_targetZoom}, Rotation: {_targetRotation}", LogCategory.GodCamera);
    }

    // Update is called once per frame
    void Update()
    {
        var input = InputManager.Instance;
        if (input == null)
        {
            DebugLogManager.LogWarning("InputManager not found", LogCategory.GodCamera);
            return;
        }

        if (!input.IsDragging && !input.IsRotating)
        {
            HandleEdgePan(input.MousePosition);
            HandleKeyboardPan(input.MoveInput);
        }
        
        HandleDragPan(input.MouseDelta, input.IsDragging);
        HandleZoom(input.ZoomInput);
        HandleRotation(input.IsRotating, input.MouseDelta);
        
        ApplyBounds();
        ApplyTerrainHeight();
        ApplySmoothing();
    }
    
    private void HandleEdgePan(Vector2 mousePosition)
    {
        if (mousePosition.x <= 0 || mousePosition.x >= Screen.width || mousePosition.y <= 0 || mousePosition.y >= Screen.height) return;
        Vector3 inputDirection = Vector3.zero;

        // Horizontal
        if (mousePosition.x < edgeMargin) inputDirection.x = -1;
        else if (mousePosition.x > Screen.width - edgeMargin) inputDirection.x = 1;

        // Vertical (Screen Y maps to World Z)
        if (mousePosition.y < edgeMargin) inputDirection.z = -1;
        else if (mousePosition.y > Screen.height - edgeMargin) inputDirection.z = 1;
        
        if (inputDirection == Vector3.zero) return;
        
        MoveTarget(inputDirection);
    }

    private void HandleKeyboardPan(Vector2 moveInput)
    {
        if (moveInput == Vector2.zero) return;
        var inputDirection = new Vector3(moveInput.x, 0, moveInput.y);
        MoveTarget(inputDirection);
    }

    private void MoveTarget(Vector3 inputDirection)
    {
        if(inputDirection.sqrMagnitude < 0.01f) return;
        var zoomPercentage = CalculateZoomPercentage();
        var dynamicSpeed = CalculateDynamicSpeed(zoomPercentage);
        var rotatedDirection = Quaternion.Euler(0, _targetRotation, 0) * inputDirection.normalized;
        _targetPosition += rotatedDirection * (dynamicSpeed * Time.deltaTime);

        DebugLogManager.Log($"Edge panning - New position: {_targetPosition}, Direction: {inputDirection}", LogCategory.GodCamera);
    }
    
    private void HandleDragPan(Vector2 mouseDelta, bool isDragging)
    {
        if (!isDragging) return;

        // Remove Time.deltaTime here for a responsive "grab" feel
        Vector3 dragMovement = new Vector3(-mouseDelta.x, 0, -mouseDelta.y) * dragSensitivity;

        dragMovement = Quaternion.Euler(0, _targetRotation, 0) * dragMovement;
        _targetPosition += dragMovement;
        DebugLogManager.Log($"Drag panning - Mouse delta: {mouseDelta}, New position: {_targetPosition}", LogCategory.GodCamera);
    }

    private void HandleZoom(float zoomInput)
    {
       if (Mathf.Abs(zoomInput) < 0.1f) return;
       _targetZoom -= zoomInput * (zoomSpeed * 0.01f);
       _targetZoom = Mathf.Clamp(_targetZoom, minZoom, maxZoom);
       DebugLogManager.Log($"Zoom input: {zoomInput}, Target zoom: {_targetZoom}", LogCategory.GodCamera);
    }

    private void HandleRotation(bool isRotating, Vector2 mouseDelta)
    {
        if (!isRotating) return;
        _targetRotation += mouseDelta.x * dragSensitivity;
        DebugLogManager.Log($"Rotating - Target rotation: {_targetRotation}", LogCategory.GodCamera);
    }

    private void ApplySmoothing()
    {
        if (movementSmoothing <= 0) 
        {
            cameraRig.position = _targetPosition;
            
            var zoomPercentage = CalculateZoomPercentage();
            var snapPitch = Mathf.Lerp(dynamicZoomPitchClose, dynamicZoomPitchFar, zoomPercentage);
            cameraPivot.rotation = Quaternion.Euler(0, _targetRotation, 0);
            cameraTransform.localPosition = new Vector3(0, _targetZoom, -_targetZoom);
            return;
        }

        // Smooth Position
        cameraRig.position = Vector3.Lerp(cameraRig.position, _targetPosition, Time.deltaTime * movementSmoothing);
    
        //Dyanic rotation based on zoom level
        var zoomPercent = (_targetZoom - minZoom) / (maxZoom - minZoom);
        var targetPitch = Mathf.Lerp(dynamicZoomPitchClose, dynamicZoomPitchFar, zoomPercent);

        var sRot = Mathf.LerpAngle(cameraPivot.eulerAngles.y, _targetRotation, Time.deltaTime * movementSmoothing);
        cameraPivot.rotation = Quaternion.Euler(targetPitch, sRot, 0);
        
        var smoothedDistance = Mathf.Lerp(Mathf.Abs(cameraTransform.localPosition.z), _targetZoom, Time.deltaTime * movementSmoothing);
        
        cameraTransform.localPosition = new Vector3(0, smoothedDistance, -smoothedDistance);
    }
    
    private void ApplyBounds()
    {
        if (!useBounds) return;
        var clampedPosition = _targetPosition;
        clampedPosition.x = Mathf.Clamp(_targetPosition.x, boundsMin.x, boundsMax.x);
        clampedPosition.z = Mathf.Clamp(_targetPosition.z, boundsMin.y, boundsMax.y);

        if (_targetPosition != clampedPosition)
        {
            DebugLogManager.Log($"Bounds applied - From: {_targetPosition}, To: {clampedPosition}", LogCategory.GodCamera);
        }
        _targetPosition = clampedPosition;
    }
    
    //every frame fire a ray downwards from the camera position and check if it hits anything
    private void ApplyTerrainHeight()
    {
        Ray ray = new Ray(_targetPosition + Vector3.up * 100f, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 200f))
        {
            _targetPosition.y = hit.point.y;
        }
    }
    
    // click to focus on a point
    public void FocusOn(Vector3 worldPoint)
    {
        _targetPosition = new Vector3(worldPoint.x, _targetPosition.y, worldPoint.z);
    }
    
    // Helper methods
    private float CalculateDynamicSpeed(float zoomPercentage)
    {
        return edgePanSpeed * Mathf.Lerp(1f, 3f, zoomPercentage);
    }
    private float CalculateZoomPercentage()
    {
        return Mathf.Clamp01((_targetZoom - minZoom) / (maxZoom - minZoom));
    }
    
    private void OnDrawGizmos()
    {
        // Draw terrain height raycast
        Vector3 rayOrigin = _targetPosition + Vector3.up * 100f;
        Vector3 rayDirection = Vector3.down;
        
        Gizmos.color = Color.green;
        Gizmos.DrawRay(rayOrigin, rayDirection * 200f);
        
        // Check for hit and draw hit point
        if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit hit, 200f))
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(hit.point, 0.5f);
        }
    }
}
