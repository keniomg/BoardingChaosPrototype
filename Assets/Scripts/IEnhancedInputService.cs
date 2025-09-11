using UnityEngine;
using System;

public interface IEnhancedInputService : IInputService
{
    event Action<Vector2> OnSwipe;
    event Action<float> OnPinch;
    event Action OnDoubleTap;

    bool IsDragging { get; }
    float DragDistance { get; }
    SwipeDirection LastSwipeDirection { get; }
}
