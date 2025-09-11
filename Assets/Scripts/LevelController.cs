using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LevelController : IInitializable, IDisposable
{
    private readonly IGameStateService _gameStateService;
    private readonly ICurrencyService _currencyService;
    private readonly IProgressService _progressService;

    private int _currentScore = 0;
    private int _movesLeft = 0;

    public LevelController(
        IGameStateService gameStateService,
        ICurrencyService currencyService,
        IProgressService progressService)
    {
        _gameStateService = gameStateService;
        _currencyService = currencyService;
        _progressService = progressService;
    }

    public void Initialize()
    {
        _gameStateService.OnStateChanged += HandleGameStateChanged;
    }

    public void Dispose()
    {
        _gameStateService.OnStateChanged -= HandleGameStateChanged;
    }

    private void HandleGameStateChanged(GameState oldState, GameState newState)
    {
        if (newState == GameState.LevelComplete)
            OnLevelCompleted();
    }

    public void AddScore(int points)
    {
        _currentScore += points;
        // Обновляем UI и т.д.
    }

    public void UseMove()
    {
        _movesLeft--;

        if (_movesLeft <= 0)
            _gameStateService.FailLevel();
    }

    private void OnLevelCompleted()
    {
        // Награда за уровень
        int coinsEarned = CalculateCoinsReward();
        int starsEarned = CalculateStars();
        bool isPerfect = _movesLeft >= 5; // Пример условия для "идеально"

        _currencyService.AddCoins(coinsEarned);
        _progressService.UpdateLevelRecord(1, _currentScore, starsEarned, isPerfect);

        Debug.Log($"Уровень завершен! +{coinsEarned} монет, {starsEarned} звезд");
    }

    private int CalculateCoinsReward()
    {
        return _currentScore / 10 + _movesLeft * 5;
    }

    private int CalculateStars()
    {
        if (_movesLeft >= 10) 
            return 3;

        if (_movesLeft >= 5) 
            return 2;

        return 1;
    }
}