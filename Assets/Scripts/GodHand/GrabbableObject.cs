using UnityEngine;

namespace GodHand
{
    [RequireComponent(typeof(Collider))]
    public class GrabbableObject : MonoBehaviour, IGrabbable
    {
        [SerializeField] private string displayName;
        [SerializeField] private Color hoverColour = new Color(0.5f, 0.5f, 1f);
        [SerializeField] private Color focusColour = new Color(1f, 0.5f, 0.5f);
        
        private Renderer _renderer;
        private Color _originalColour;
        private bool _isFocused;
        
        //IGrabbable properties
        public GameObject Go => gameObject;
        public string DisplayName => displayName;
        public bool CanBeGrabbed => true;
        
        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            if (_renderer != null)
            {
                _originalColour = _renderer.material.color;
            }
        }

        public void OnHoverEnter()
        {
            DebugLogManager.Log($"Hovering over {DisplayName}", LogCategory.InputManager);
            if(_renderer != null) _renderer.material.color = hoverColour;
        }

        public void OnHoverExit()
        {
            DebugLogManager.Log($"Hovering over {DisplayName}", LogCategory.InputManager);
            if(_renderer != null) _renderer.material.color = _originalColour;
        }
        
        public void OnFocus()
        {
            DebugLogManager.Log($"Focused: {displayName}", LogCategory.GodHand);
            _isFocused = true;
            if (_renderer != null)
            {
                _renderer.material.color = focusColour;
            }
        }

        public void OnUnfocus()
        {
            DebugLogManager.Log($"Unfocused: {displayName}", LogCategory.GodHand);
            _isFocused = false;
            if (_renderer != null)
            {
                _renderer.material.color = _originalColour;
            }
        }
    }
}