public interface IProgressService
{
    LevelRecord GetLevelRecord(int levelId);
    void UpdateLevelRecord(int levelId, int score, int stars);
    void UnlockLevel(int levelId);
    bool IsLevelUnlocked(int levelId);
    int GetTotalStars();
    void ResetProgress();
}