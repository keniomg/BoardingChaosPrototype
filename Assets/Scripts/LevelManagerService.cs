using UnityEngine;
using Zenject;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class LevelManagerService : ILevelManagerService, IInitializable
{
    public LevelData CurrentLevel { get; private set; }
    public int CurrentLevelId { get; private set; }

    public event Action<LevelData> OnLevelLoaded;
    public event Action OnLevelUnloaded;

    private readonly DiContainer _container;
    private readonly IProgressService _progressService;
    private readonly IGameStateService _gameStateService;

    private Dictionary<int, LevelData> _cachedLevels = new Dictionary<int, LevelData>();

    public LevelManagerService(
        DiContainer container,
        IProgressService progressService,
        IGameStateService gameStateService)
    {
        _container = container;
        _progressService = progressService;
        _gameStateService = gameStateService;
    }

    public void Initialize()
    {
        Debug.Log("LevelManagerService initialized");
        PreloadLevels();
    }

    public async Task LoadLevel(int levelId)
    {
        if (IsLevelAvailable(levelId) == false)
        {
            Debug.LogWarning($"Level {levelId} is not available");

            return;
        }

        // Уведомляем о начале загрузки
        _gameStateService.ChangeState(GameState.Loading);

        try
        {
            // Выгружаем текущий уровень если есть
            UnloadLevel();

            // Загружаем данные уровня
            CurrentLevel = GetLevelData(levelId);
            CurrentLevelId = levelId;

            // Ждем завершения загрузки (можно добавить асинхронные операции)
            await Task.Delay(100); // Имитация загрузки

            // Уведомляем о завершении загрузки
            OnLevelLoaded?.Invoke(CurrentLevel);

            Debug.Log($"Level {levelId} loaded successfully");
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to load level {levelId}: {ex.Message}");
            _gameStateService.ChangeState(GameState.LevelSelection);
        }
    }

    public void UnloadLevel()
    {
        if (CurrentLevel == null) 
            return;

        // Очищаем ресурсы уровня
        CurrentLevel = null;
        OnLevelUnloaded?.Invoke();

        Debug.Log("Level unloaded");
    }

    public LevelData GetLevelData(int levelId)
    {
        if (_cachedLevels.TryGetValue(levelId, out var level))
            return level;

        // Загружаем уровень из ресурсов
        var levelPath = $"Levels/Level_{levelId}";
        var levelData = Resources.Load<LevelData>(levelPath);

        if (levelData == null)
        {
            Debug.LogError($"Level data not found: {levelPath}");

            return null;
        }

        _cachedLevels[levelId] = levelData;

        return levelData;
    }

    public List<LevelData> GetAllLevels()
    {
        var levels = new List<LevelData>();

        // Загружаем все доступные уровни
        for (int i = 1; i <= 50; i++) // Предполагаем максимум 50 уровней
        {
            var level = GetLevelData(i);

            if (level != null)
            {
                levels.Add(level);
            }
            else
            {
                break;
            }
        }

        return levels;
    }

    public bool IsLevelAvailable(int levelId)
    {
        // Первый уровень всегда доступен
        if (levelId == 1) 
            return true;

        // Проверяем прогресс игрока
        return _progressService.IsLevelUnlocked(levelId);
    }

    private void PreloadLevels()
    {
        // Предзагружаем первые несколько уровней для быстрого доступа
        for (int i = 1; i <= 5; i++)
        {
            GetLevelData(i);
        }
    }
}