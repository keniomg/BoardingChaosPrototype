using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class MenuService : IInitializable, IDisposable
{
    private readonly IGameStateService _gameStateService;
    private readonly ILevelService _levelService;
    private readonly IProgressService _progressService;

    private GameObject _mainMenuPanel;
    private GameObject _levelSelectionPanel;

    public MenuService(IGameStateService gameStateService, ILevelService levelService, IProgressService progressService)
    {
        _gameStateService = gameStateService;
        _levelService = levelService;
        _progressService = progressService;
    }

    public void Initialize()
    {
        CreateMainMenu();
        ShowMainMenu();
    }

    public void Dispose()
    {
        // Очистка UI
    }

    private void CreateMainMenu()
    {
        // Создание UI главного меню
        _mainMenuPanel = CreatePanel("MainMenu");
        CreateButton("Играть", StartGame, _mainMenuPanel);
        CreateButton("Выбор уровня", ShowLevelSelection, _mainMenuPanel);
        CreateButton("Настройки", ShowSettings, _mainMenuPanel);
        CreateButton("Выход", QuitGame, _mainMenuPanel);
    }

    private void ShowMainMenu()
    {
        _mainMenuPanel.SetActive(true);
        _gameStateService.ChangeState(GameState.MainMenu);
    }

    private void StartGame()
    {
        _mainMenuPanel.SetActive(false);
        _gameStateService.ChangeState(GameState.Gameplay);
    }

    private void ShowLevelSelection()
    {
        CreateLevelSelectionUI();
        _mainMenuPanel.SetActive(false);
        _levelSelectionPanel.SetActive(true);
    }

    private void CreateLevelSelectionUI()
    {
        if (_levelSelectionPanel == null)
        {
            _levelSelectionPanel = CreatePanel("LevelSelection");
            CreateLevelButtons();
            CreateButton("Назад", () =>
            {
                _levelSelectionPanel.SetActive(false);
                ShowMainMenu();
            }, _levelSelectionPanel);
        }
    }

    private void CreateLevelButtons()
    {
        for (int i = 1; i <= 20; i++) // Предполагаем 20 уровней
        {
            int levelId = i;
            bool isUnlocked = _progressService.IsLevelUnlocked(levelId);
            string buttonText = isUnlocked ? $"Уровень {levelId}" : "Заблокировано";

            var button = CreateButton(buttonText, () => LoadLevel(levelId), _levelSelectionPanel);
            button.interactable = isUnlocked;
        }
    }

    private void LoadLevel(int levelId)
    {
        _levelService.LoadLevel(levelId);
        _levelSelectionPanel.SetActive(false);
        _gameStateService.ChangeState(GameState.Gameplay);
    }

    private GameObject CreatePanel(string name)
    {
        var panel = new GameObject(name);
        // Добавляем компоненты UI...
        return panel;
    }

    private Button CreateButton(string text, Action onClick, GameObject parent)
    {
        var buttonObj = new GameObject($"Button_{text}");
        var button = buttonObj.AddComponent<Button>();
        // Настройка кнопки...
        return button;
    }

    private void ShowSettings() { /* ... */ }
    private void QuitGame() { /* ... */ }
}