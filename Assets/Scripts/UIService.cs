using UnityEngine;
using Zenject;
using TMPro;
using System;
using DG.Tweening;

public class UIService : IUIService, IInitializable, IDisposable
{
    private readonly ICurrencyService _currencyService;
    private readonly IGameStateService _gameStateService;

    // Ссылки на UI элементы (должны быть привязаны в инспекторе)
    private TextMeshProUGUI _scoreText;
    private TextMeshProUGUI _movesText;
    private TextMeshProUGUI _coinsText;
    private TextMeshProUGUI _premiumText;
    private GameObject _levelCompletePanel;
    private GameObject _levelFailedPanel;

    public UIService(ICurrencyService currencyService, IGameStateService gameStateService)
    {
        _currencyService = currencyService;
        _gameStateService = gameStateService;
    }

    public void Initialize()
    {
        // Находим UI элементы (лучше использовать binding через [SerializeField])
        FindUIElements();
        SetupEventListeners();

        Debug.Log("UIService initialized");
    }

    public void Dispose()
    {
        RemoveEventListeners();
    }

    private void FindUIElements()
    {
        // Здесь должна быть логика поиска UI элементов
        // Например: _scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
    }

    private void SetupEventListeners()
    {
        _currencyService.OnCoinsChanged += UpdateCoins;
        _currencyService.OnPremiumCurrencyChanged += UpdatePremiumCurrency;
        _gameStateService.OnStateChanged += HandleGameStateChanged;
    }

    private void RemoveEventListeners()
    {
        _currencyService.OnCoinsChanged -= UpdateCoins;
        _currencyService.OnPremiumCurrencyChanged -= UpdatePremiumCurrency;
        _gameStateService.OnStateChanged -= HandleGameStateChanged;
    }

    public void UpdateScore(int score)
    {
        if (_scoreText != null)
        {
            _scoreText.text = $"Очки: {score}";
            PlayTextAnimation(_scoreText);
        }
    }

    public void UpdateMoves(int moves)
    {
        if (_movesText != null)
        {
            _movesText.text = $"Ходы: {moves}";

            if (moves <= 3) // Предупреждение при малом количестве ходов
            {
                _movesText.color = Color.red;
                PlayWarningAnimation(_movesText);
            }
            else
            {
                _movesText.color = Color.white;
            }
        }
    }

    public void UpdateCoins(int coins)
    {
        if (_coinsText != null)
        {
            _coinsText.text = $"Монеты: {coins}";
            PlayTextAnimation(_coinsText);
        }
    }

    public void UpdatePremiumCurrency(int premium)
    {
        if (_premiumText != null)
        {
            _premiumText.text = $"Премиум: {premium}";
        }
    }

    public void ShowLevelComplete(int score, int stars, int coinsEarned)
    {
        if (_levelCompletePanel != null)
        {
            _levelCompletePanel.SetActive(true);

            // Анимация появления
            _levelCompletePanel.transform.localScale = Vector3.zero;
            _levelCompletePanel.transform.DOScale(Vector3.one, 0.5f)
                .SetEase(Ease.OutBack);

            // Здесь обновляем текст с результатами
        }
    }

    public void ShowLevelFailed()
    {
        if (_levelFailedPanel != null)
        {
            _levelFailedPanel.SetActive(true);
            _levelFailedPanel.transform.DOScale(Vector3.one, 0.5f)
                .SetEase(Ease.OutBack);
        }
    }

    public void ShowMessage(string message, float duration = 2f)
    {
        // Создаем всплывающее сообщение
        CreateFloatingMessage(message, duration);
    }

    private void HandleGameStateChanged(GameState oldState, GameState newState)
    {
        switch (newState)
        {
            case GameState.LevelComplete:
                // Показываем UI завершения уровня
                break;

            case GameState.LevelFailed:
                ShowLevelFailed();
                break;

            case GameState.Paused:
                // Показываем UI паузы
                break;
        }
    }

    private void PlayTextAnimation(TextMeshProUGUI text)
    {
        text.transform.DOKill();
        text.transform.localScale = Vector3.one;
        text.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f);
    }

    private void PlayWarningAnimation(TextMeshProUGUI text)
    {
        text.transform.DOKill();
        text.transform.DOShakePosition(0.5f, 10f);
    }

    private void CreateFloatingMessage(string message, float duration)
    {
        // Создание плавающего сообщения
        var messageObj = new GameObject("FloatingMessage");
        var text = messageObj.AddComponent<TextMeshPro>();
        text.text = message;
        text.fontSize = 4;
        text.color = Color.yellow;
        text.alignment = TextAlignmentOptions.Center;

        messageObj.transform.position = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0.7f, 10f));

        // Анимация
        messageObj.transform.DOMoveY(messageObj.transform.position.y + 2f, duration)
            .SetEase(Ease.OutQuad);

        text.DOFade(0f, duration)
            .OnComplete(() => GameObject.Destroy(messageObj));
    }
}