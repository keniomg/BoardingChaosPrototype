using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GameStateService : IGameStateService, IInitializable
{
    public GameState CurrentState { get; private set; } = GameState.Loading;
    public event Action<GameState, GameState> OnStateChanged;

    private readonly ILevelLoaderService _levelService;
    private readonly IPassengerService _passengerService;
    private readonly ICarService _carService;

    public GameStateService(ILevelLoaderService levelService, IPassengerService passengerService, ICarService carService)
    {
        _levelService = levelService;
        _passengerService = passengerService;
        _carService = carService;
    }

    public void Initialize()
    {
        ChangeState(GameState.MainMenu);
    }

    public void ChangeState(GameState newState)
    {
        if (CurrentState == newState) return;

        var previousState = CurrentState;
        CurrentState = newState;

        OnStateChanged?.Invoke(previousState, newState);
        HandleStateChange(previousState, newState);

        Debug.Log($"Состояние игры изменено: {previousState} -> {newState}");
    }

    public bool IsState(GameState state)
    {
        return CurrentState == state;
    }

    public void PauseGame()
    {
        if (CurrentState == GameState.Gameplay)
        {
            ChangeState(GameState.Paused);
            Time.timeScale = 0f;
        }
    }

    public void ResumeGame()
    {
        if (CurrentState == GameState.Paused)
        {
            ChangeState(GameState.Gameplay);
            Time.timeScale = 1f;
        }
    }

    public void RestartLevel()
    {
        CleanupCurrentLevel();
        ChangeState(GameState.Gameplay);
        // Здесь будет логика перезагрузки уровня
    }

    public void CompleteLevel()
    {
        ChangeState(GameState.LevelComplete);
        // Здесь будет логика завершения уровня
    }

    public void FailLevel()
    {
        ChangeState(GameState.LevelFailed);
        // Здесь будет логика провала уровня
    }

    private void HandleStateChange(GameState previousState, GameState newState)
    {
        switch (newState)
        {
            case GameState.Gameplay:
                Time.timeScale = 1f;
                break;

            case GameState.Paused:
                Time.timeScale = 0f;
                break;

            case GameState.MainMenu:
                CleanupCurrentLevel();
                Time.timeScale = 1f;
                break;
        }
    }

    private void CleanupCurrentLevel()
    {
        _passengerService.Cleanup();
        _carService.Cleanup();
        // Дополнительная очистка уровня
    }
}