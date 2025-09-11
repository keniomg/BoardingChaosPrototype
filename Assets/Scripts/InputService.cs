using System;
using UnityEngine.InputSystem;
using UnityEngine;
using Zenject;

public class InputService : IInputService, IInitializable, IDisposable
{
    public event Action<Vector2> OnTap;
    public event Action<Vector2> OnDrag;
    public event Action OnPause;

    public Vector2 PointerPosition => Mouse.current.position.ReadValue();
    public bool IsPointerOverUI => IsPointerOverUIElement();

    private GameInputActions _inputActions;
    private readonly Camera _mainCamera;

    public InputService()
    {
        _mainCamera = Camera.main;
        _inputActions = new GameInputActions();
    }

    public void Initialize()
    {
        SetupInputCallbacks();
        Enable();

        Debug.Log("InputService initialized");
    }

    public void Dispose()
    {
        Disable();
        _inputActions.Dispose();
    }

    public void Enable()
    {
        _inputActions.Enable();
    }

    public void Disable()
    {
        _inputActions.Disable();
    }

    private void SetupInputCallbacks()
    {
        // Тап/клик
        _inputActions.Gameplay.Tap.performed += ctx =>
        {
            if (!IsPointerOverUI)
            {
                OnTap?.Invoke(PointerPosition);
            }
        };

        // Драг
        _inputActions.Gameplay.Drag.performed += ctx =>
        {
            if (!IsPointerOverUI)
            {
                OnDrag?.Invoke(ctx.ReadValue<Vector2>());
            }
        };

        // Пауза
        _inputActions.Gameplay.Pause.performed += ctx => OnPause?.Invoke();
    }

    public Vector2 ScreenToWorldPoint(Vector2 screenPosition)
    {
        return _mainCamera.ScreenToWorldPoint(screenPosition);
    }

    public Vector2Int ScreenToGridPosition(Vector2 screenPosition)
    {
        var worldPos = ScreenToWorldPoint(screenPosition);
        return new Vector2Int(
            Mathf.FloorToInt(worldPos.x),
            Mathf.FloorToInt(worldPos.y)
        );
    }

    private bool IsPointerOverUIElement()
    {
        // Реализация проверки нахождения над UI
        // Можно использовать EventSystem.current.IsPointerOverGameObject()
        return false;
    }
}