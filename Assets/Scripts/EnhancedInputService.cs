using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class EnhancedInputService : IInputService, IInitializable
{
    private readonly GameInputActions _gameInputActions;
    private bool _isEnabled = false;

    public EnhancedInputService()
    {
        _gameInputActions = new GameInputActions();
    }

    public void Initialize()
    {
        Debug.Log("EnhancedInputService initialized");
    }

    public void Enable()
    {
        if (_isEnabled) return;

        _gameInputActions.Enable();
        _isEnabled = true;
        Debug.Log("EnhancedInputService enabled");
    }

    public void Disable()
    {
        if (!_isEnabled) return;

        _gameInputActions.Disable();
        _isEnabled = false;
        Debug.Log("EnhancedInputService disabled");
    }

    public Vector2 GetMovement()
    {
        return _gameInputActions.Gameplay.Movement.ReadValue<Vector2>();
    }

    public bool IsJumpPressed()
    {
        return _gameInputActions.Gameplay.Jump.triggered;
    }

    public bool IsAttackPressed()
    {
        return _gameInputActions.Gameplay.Attack.triggered;
    }

    // ƒополнительные методы дл€ конкретных действий
    public GameInputActions.GameplayActions GetGameplayActions()
    {
        return _gameInputActions.Gameplay;
    }
}