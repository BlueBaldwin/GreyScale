public enum GodHandState
{
    /// Hand exists but isn't interacting. Cursor over empty space.
    Idle,

    /// Cursor over a grabbable object. Visual feedback active.
    Hovering,

    /// Player tapped to inspect. Object highlighted but not moved.
    Focused,

    /// Player is holding. Object attaching to hand (brief transition).
    Grabbing,

    /// Object in hand, following cursor with spring physics.
    Dragging,

    /// Mouse released. Calculating throw or drop (brief transition).
    Releasing
}
