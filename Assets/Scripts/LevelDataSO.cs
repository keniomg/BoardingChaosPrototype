using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Zenject;

[CreateAssetMenu(fileName = "New Level", menuName = "Game/Level Data")]
public class LevelDataSO : ScriptableObject
{
    public int MovesForPerfect { get; private set; } = 10;
    public int MovesForGood { get; private set; } = 15;
    public int MovesForOk { get; private set; } = 20;

    public int LevelId;
    public string LevelName;

    [Header("Grid Configuration")]
    public const int GridWidth = 4;
    public const int GridHeight = 8;

    [SerializeField] private List<CellConfiguration> _cellConfigurations = new List<CellConfiguration>();
    [SerializeField] private List<CarConfiguration> _carConfigurations = new List<CarConfiguration>();

    // Словари для быстрого доступа
    private Dictionary<Vector2Int, CellConfiguration> _cellDictionary;
    private bool _isInitialized = false;

    public void Initialize()
    {
        if (_isInitialized) return;

        _cellDictionary = new Dictionary<Vector2Int, CellConfiguration>();
        foreach (var cell in _cellConfigurations)
        {
            _cellDictionary[cell.gridPosition] = cell;
        }

        _isInitialized = true;
    }

    public CellConfiguration GetCellConfiguration(Vector2Int gridPosition)
    {
        Initialize();
        return _cellDictionary.TryGetValue(gridPosition, out var config) ? config : null;
    }

    public CellConfiguration GetCellConfiguration(int x, int y)
    {
        return GetCellConfiguration(new Vector2Int(x, y));
    }

    public List<CarConfiguration> GetCarConfigurations()
    {
        return new List<CarConfiguration>(_carConfigurations);
    }

    // Метод для редактора чтобы добавлять конфигурации
    public void AddCellConfiguration(Vector2Int gridPosition, ChairType chairType, PassengerType passengerType, bool hasCoin)
    {
        var config = new CellConfiguration
        {
            gridPosition = gridPosition,
            chairType = chairType,
            passengerType = passengerType,
            hasCoin = hasCoin
        };

        _cellConfigurations.Add(config);
        _isInitialized = false; // Сбросить кэш
    }

    public void ClearAllConfigurations()
    {
        _cellConfigurations.Clear();
        _carConfigurations.Clear();
        _isInitialized = false;
    }
}

public class LevelManagerService : ILevelManagerService, IInitializable
{
    [SerializeField] private List<LevelDataSO> _builtInLevels = new List<LevelDataSO>();

    private readonly IProgressService _progressService;
    private Dictionary<string, LevelDataSO> _levelsDictionary = new Dictionary<string, LevelDataSO>();

    [Inject]
    public LevelManagerService(IProgressService progressService)
    {
        _progressService = progressService;
    }

    public void Initialize()
    {
        BuildLevelsDictionary();
        EnsureFirstLevelUnlocked();
    }

    public List<LevelDataSO> GetAllLevels()
    {
        return new List<LevelDataSO>(_builtInLevels);
    }

    public LevelDataSO GetLevelById(string levelId)
    {
        return _levelsDictionary.TryGetValue(levelId, out var level) ? level : null;
    }

    public LevelDataSO GetLevelByIndex(int levelIndex)
    {
        return _builtInLevels.FirstOrDefault(level => level.levelIndex == levelIndex);
    }

    public LevelDataSO GetNextLevel(LevelDataSO currentLevel)
    {
        if (currentLevel == null) return GetFirstUnlockedLevel();

        int nextIndex = currentLevel.levelIndex + 1;
        return GetLevelByIndex(nextIndex);
    }

    public LevelDataSO GetFirstUnlockedLevel()
    {
        foreach (var level in _builtInLevels.OrderBy(l => l.levelIndex))
        {
            if (IsLevelUnlocked(level.levelId))
                return level;
        }
        return _builtInLevels.FirstOrDefault();
    }

    public bool IsLevelUnlocked(string levelId)
    {
        var level = GetLevelById(levelId);
        if (level == null) return false;

        // Первый уровень всегда разблокирован
        if (level.levelIndex == 1) return true;

        return _progressService.IsLevelUnlocked(level.levelIndex);
    }

    public void UnlockLevel(string levelId)
    {
        var level = GetLevelById(levelId);
        if (level != null)
        {
            _progressService.UnlockLevel(level.levelIndex);
        }
    }

    public void CompleteLevel(string levelId, int stars, int score)
    {
        var level = GetLevelById(levelId);
        if (level != null)
        {
            bool isPerfect = stars == 3;
            _progressService.UpdateLevelRecord(level.levelIndex, score, stars, isPerfect);

            // Автоматически разблокируем следующий уровень если получили 2+ звезды
            if (stars >= 2)
            {
                var nextLevel = GetNextLevel(level);
                if (nextLevel != null)
                {
                    UnlockLevel(nextLevel.LevelId);
                }
            }
        }
    }

    public LevelRecord GetLevelProgress(string levelId)
    {
        var level = GetLevelById(levelId);

        if (level == null) 
            return new LevelRecord();

        var record = _progressService.GetLevelRecord(level.LevelId);

        return new LevelRecord
        {
            IsUnlocked = IsLevelUnlocked(levelId),
            BestStars = record.BestStars,
            BestScore = record.BestScore,
        };
    }

    public int GetTotalStars()
    {
        return _progressService.GetTotalStars();
    }

    private void BuildLevelsDictionary()
    {
        _levelsDictionary.Clear();

        foreach (var level in _builtInLevels)
        {
            if (level != null && !string.IsNullOrEmpty(level.LevelId))
            {
                _levelsDictionary[level.LevelId] = level;
            }
        }

        Debug.Log($"Level manager initialized with {_levelsDictionary.Count} levels");
    }

    private void EnsureFirstLevelUnlocked()
    {
        // Убеждаемся что первый уровень разблокирован
        var firstLevel = _builtInLevels.FirstOrDefault(level => level.levelIndex == 1);
        if (firstLevel != null && !IsLevelUnlocked(firstLevel.levelId))
        {
            UnlockLevel(firstLevel.levelId);
        }
    }

    // Метод для редактора чтобы обновить индексы уровней
    [ContextMenu("Update Level Indices")]
    private void UpdateLevelIndices()
    {
        for (int i = 0; i < _builtInLevels.Count; i++)
        {
            if (_builtInLevels[i] != null)
            {
                _builtInLevels[i].levelIndex = i + 1;
            }
        }
        Debug.Log("Level indices updated");
    }
}