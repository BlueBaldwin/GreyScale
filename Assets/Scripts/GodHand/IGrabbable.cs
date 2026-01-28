using UnityEngine;

public interface IGrabbable
{
    GameObject Go { get; }
        
    string DisplayName { get; }
    bool CanBeGrabbed { get; }
        
    void OnHoverEnter()
    {
            
    }

    void OnHoverExit()
    {
            
    }

    void OnFocus()
    {
            
    }
        
    void OnUnfocus()
    {
            
    }
}
