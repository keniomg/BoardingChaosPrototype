using UnityEngine;
using Zenject;

public class GameController : IInitializable
{
    private readonly ILevelService _levelService;
    private readonly IUIService _uiService;
    
    private LevelData _currentLevelData;

    [Inject]
    public GameController(
        ILevelService levelService,
        IUIService uiService)
    {
        _levelService = levelService;
        _uiService = uiService;
    }

    public void Initialize()
    {
        Debug.Log("GameController initialized");
        // Теперь уровень загружается только когда игрок выберет его в меню
    }

    public async void StartLevel(string levelId)
    {
        // Загружаем данные уровня
        _currentLevelData = _levelManagerService.GetLevelData(levelId);

        if (_currentLevelData == null)
        {
            Debug.LogError($"Level {levelId} not found!");

            return;
        }

        // Показываем экран загрузки
        _uiService.ShowLoadingScreen();
        
        // Загружаем уровень
        _levelService.LoadLevel(_currentLevelData);
        
        // Скрываем экран загрузки
        _uiService.HideLoadingScreen();
        
        // Показываем игровой UI
        _uiService.ShowGameUI();
        
        Debug.Log($"Level '{_currentLevelData.LevelName}' started");
    }

    public void EndLevel(bool isWin, int movesCount)
    {
        // Сохраняем прогресс
        if (isWin)
        {
            _levelManagerService.CompleteLevel(_currentLevelData.LevelId, movesCount);
        }
        
        // Показываем результаты
        _uiService.ShowLevelResults(isWin, movesCount);
        
        // Выгружаем уровень
        _levelService.UnloadLevel();
        
        // Возвращаем в меню
        _uiService.ShowMainMenu();
    }

    public void PauseGame()
    {
        // Логика паузы
        _uiService.ShowPauseMenu();
    }

    public void ResumeGame()
    {
        // Логика возобновления
        _uiService.HidePauseMenu();
    }

    public void ReturnToMenu()
    {
        if (_levelService.IsLevelLoaded)
        {
            _levelService.UnloadLevel();
        }
        
        _uiService.ShowMainMenu();
    }
}
