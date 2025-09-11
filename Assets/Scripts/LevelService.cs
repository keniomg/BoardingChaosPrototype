using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class LevelService : ILevelService, IInitializable
{
    public LevelData CurrentLevel { get; private set; }
    public int CurrentLevelId { get; private set; }
    public event Action<LevelData> OnLevelLoaded;

    private readonly DiContainer _container;
    private readonly IProgressService _progressService;
    private List<LevelData> _allLevels = new List<LevelData>();

    public LevelService(DiContainer container, IProgressService progressService)
    {
        _container = container;
        _progressService = progressService;
    }

    public void Initialize()
    {
        LoadAllLevels();
        LoadLevel(1); // Загружаем первый уровень по умолчанию
    }

    public void LoadLevel(int levelId)
    {
        if (levelId <= 0 || levelId > _allLevels.Count) return;

        CurrentLevelId = levelId;
        CurrentLevel = _allLevels[levelId - 1];

        OnLevelLoaded?.Invoke(CurrentLevel);
        Debug.Log($"Уровень {levelId} загружен: {CurrentLevel.LevelName}");
    }

    public void LoadNextLevel()
    {
        if (HasNextLevel())
        {
            LoadLevel(CurrentLevelId + 1);
        }
    }

    public void ReloadCurrentLevel()
    {
        LoadLevel(CurrentLevelId);
    }

    public bool HasNextLevel()
    {
        return CurrentLevelId < _allLevels.Count &&
               _progressService.IsLevelUnlocked(CurrentLevelId + 1);
    }

    private void LoadAllLevels()
    {
        // Загрузка всех уровней из Resources
        var levels = Resources.LoadAll<LevelData>("Levels");
        _allLevels = levels.OrderBy(l => l.name).ToList();

        Debug.Log($"Загружено {_allLevels.Count} уровней");
    }
}