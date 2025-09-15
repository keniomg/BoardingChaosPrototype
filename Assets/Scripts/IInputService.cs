using UnityEngine;
using System;

public interface IInputService
{
    // События ввода
    event Action OnPrimaryAction;
    event Action OnSecondaryAction;
    event Action OnCancel;
    event Action<Vector2> OnMove;

    // Состояния ввода
    Vector2 MousePosition { get; }
    Vector2 MoveDirection { get; }
    bool IsPrimaryPressed { get; }
    bool IsSecondaryPressed { get; }

    // Методы управления
    void Enable();
    void Disable();
    bool IsEnabled { get; }

    // Специфичные проверки
    bool WasPrimaryPressedThisFrame();
    bool WasSecondaryPressedThisFrame();
    bool WasCancelPressedThisFrame();

    void SwitchContext(InputContext context);
}
