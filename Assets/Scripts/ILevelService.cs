using System;
using System.Collections;

public interface ILevelService
{
    LevelData CurrentLevel { get; }
    int CurrentLevelId { get; }
    event Action<LevelData> OnLevelLoaded;

    void LoadLevel(int levelId);
    void LoadNextLevel();
    void ReloadCurrentLevel();
    bool HasNextLevel();
}
