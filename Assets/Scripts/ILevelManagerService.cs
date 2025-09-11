using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ILevelManagerService
{
    LevelData CurrentLevel { get; }
    int CurrentLevelId { get; }
    event Action<LevelData> OnLevelLoaded;
    event Action OnLevelUnloaded;

    Task LoadLevel(int levelId);
    void UnloadLevel();
    LevelData GetLevelData(int levelId);
    List<LevelData> GetAllLevels();
    bool IsLevelAvailable(int levelId);
}
