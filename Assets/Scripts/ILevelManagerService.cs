using System.Collections.Generic;

public interface ILevelManagerService
{
    List<LevelDataSO> GetAllLevels();
    LevelDataSO GetLevelById(string levelId);
    LevelDataSO GetLevelByIndex(int levelIndex);
    LevelDataSO GetNextLevel(LevelDataSO currentLevel);
    LevelDataSO GetFirstUnlockedLevel();
    bool IsLevelUnlocked(string levelId);
    void UnlockLevel(string levelId);
    void CompleteLevel(string levelId, int stars, int score);
    LevelProgress GetLevelProgress(string levelId);
    int GetCompletedLevelsCount();
}
