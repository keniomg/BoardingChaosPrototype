using System;
using UnityEngine;

public interface IInputService
{
    event Action<Vector2> OnTap;
    event Action<Vector2> OnDrag;
    event Action OnPause;

    Vector2 PointerPosition { get; }
    bool IsPointerOverUI { get; }
    void Enable();
    void Disable();
}