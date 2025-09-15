using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;
using System;

public class EnhancedInputService : IInputService, IInitializable, IDisposable
{
    private readonly GameInputActions _inputActions;
    private InputContext _currentContext = InputContext.Gameplay;

    // События
    public event Action OnPrimaryAction;
    public event Action OnSecondaryAction;
    public event Action OnCancel;
    public event Action<Vector2> OnMove;

    // Свойства
    public Vector2 MousePosition => _inputActions.Gameplay.MousePosition.ReadValue<Vector2>();
    public Vector2 MoveDirection => _inputActions.Gameplay.Move.ReadValue<Vector2>();
    public bool IsPrimaryPressed => _inputActions.Gameplay.PrimaryAction.IsPressed();
    public bool IsSecondaryPressed => _inputActions.Gameplay.SecondaryAction.IsPressed();
    public bool IsEnabled { get; private set; }

    public EnhancedInputService()
    {
        _inputActions = new GameInputActions();
    }

    public void Initialize()
    {
        Debug.Log("EnhancedInputService initialized");
        SubscribeToEvents();
        Enable();
    }

    public void Dispose()
    {
        UnsubscribeFromEvents();
        Disable();
    }

    public void Enable()
    {
        if (IsEnabled) 
            return;

        _inputActions.Enable();
        IsEnabled = true;
        SwitchContext(_currentContext);
    }

    public void Disable()
    {
        if (IsEnabled == false) 
            return;

        _inputActions.Disable();
        IsEnabled = false;
    }

    public bool WasPrimaryPressedThisFrame()
    {
        return _inputActions.Gameplay.PrimaryAction.WasPressedThisFrame();
    }

    public bool WasSecondaryPressedThisFrame()
    {
        return _inputActions.Gameplay.SecondaryAction.WasPressedThisFrame();
    }

    public bool WasCancelPressedThisFrame()
    {
        return _inputActions.Gameplay.Cancel.WasPressedThisFrame();
    }

    public void SwitchContext(InputContext context)
    {
        _currentContext = context;

        // Отключаем все action maps
        _inputActions.Gameplay.Disable();
        _inputActions.UI.Disable();
        _inputActions.Menu.Disable();

        // Включаем нужный action map
        switch (context)
        {
            case InputContext.Gameplay:
                _inputActions.Gameplay.Enable();
                break;
            case InputContext.UI:
                _inputActions.UI.Enable();
                break;
            case InputContext.Menu:
                _inputActions.Menu.Enable();
                break;
        }

        Debug.Log($"Input context switched to: {context}");
    }

    private void SubscribeToEvents()
    {
        _inputActions.Gameplay.PrimaryAction.performed += OnPrimaryActionPerformed;
        _inputActions.Gameplay.SecondaryAction.performed += OnSecondaryActionPerformed;
        _inputActions.Gameplay.Cancel.performed += OnCancelPerformed;
        _inputActions.Gameplay.Move.performed += OnMovePerformed;
    }

    private void UnsubscribeFromEvents()
    {
        _inputActions.Gameplay.PrimaryAction.performed -= OnPrimaryActionPerformed;
        _inputActions.Gameplay.SecondaryAction.performed -= OnSecondaryActionPerformed;
        _inputActions.Gameplay.Cancel.performed -= OnCancelPerformed;
        _inputActions.Gameplay.Move.performed -= OnMovePerformed;
    }

    private void OnPrimaryActionPerformed(InputAction.CallbackContext context)
    {
        OnPrimaryAction?.Invoke();
    }

    private void OnSecondaryActionPerformed(InputAction.CallbackContext context)
    {
        OnSecondaryAction?.Invoke();
    }

    private void OnCancelPerformed(InputAction.CallbackContext context)
    {
        OnCancel?.Invoke();
    }

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        OnMove?.Invoke(context.ReadValue<Vector2>());
    }
}