using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ProgressService : IProgressService, IInitializable
{
    private const string ProgressKey = "game_progress";
    private const string InlockedLevelsKey = "unlocked_levels";

    private Dictionary<int, LevelRecord> _levelRecords = new Dictionary<int, LevelRecord>();
    private HashSet<int> _unlockedLevels = new HashSet<int>();

    public void Initialize()
    {
        LoadProgress();

        if (_unlockedLevels.Count == 0)
            UnlockLevel(1);
    }

    public LevelRecord GetLevelRecord(int levelId)
    {
        if (_levelRecords.TryGetValue(levelId, out var record))
            return record;

        return new LevelRecord();
    }

    public void UpdateLevelRecord(int levelId, int score, int stars)
    {
        var currentRecord = GetLevelRecord(levelId);

        bool isNewRecord = false;
        bool isPerfect = stars == 3;

        if (score > currentRecord.BestScore)
        {
            currentRecord.BestScore = score;
            isNewRecord = true;
        }

        if (stars > currentRecord.BestStars)
        {
            currentRecord.BestStars = stars;
            isNewRecord = true;

            // Разблокируем следующий уровень если получили 1+ звезды
            if (stars >= 1 && IsLevelUnlocked(levelId))
                UnlockLevel(levelId + 1);
        }

        currentRecord.IsCompleted = currentRecord.BestStars >= 1;
        currentRecord.IsPerfectlyCompleted |= isPerfect;

        _levelRecords[levelId] = currentRecord;

        if (isNewRecord)
        {
            SaveProgress();
            Debug.Log($"Обновлен рекорд уровня {levelId}: {score} очков, {stars} звезд");
        }
    }

    public void UnlockLevel(int levelId)
    {
        if (levelId <= 0) 
            return;

        _unlockedLevels.Add(levelId);
        SaveProgress();

        Debug.Log($"Уровень {levelId} разблокирован");
    }

    public bool IsLevelUnlocked(int levelId)
    {
        return _unlockedLevels.Contains(levelId);
    }

    public int GetTotalStars()
    {
        int totalStars = 0;

        foreach (var record in _levelRecords.Values)
            totalStars += record.BestStars;

        return totalStars;
    }

    public void ResetProgress()
    {
        _levelRecords.Clear();
        _unlockedLevels.Clear();

        UnlockLevel(1);

        SaveProgress();
        Debug.Log("Прогресс полностью сброшен");
    }

    private void LoadProgress()
    {
        string recordsJson = PlayerPrefs.GetString(ProgressKey, "");

        if (string.IsNullOrEmpty(recordsJson) == false)
        {
            var wrapper = JsonUtility.FromJson<LevelRecordsWrapper>(recordsJson);

            if (wrapper != null)
                _levelRecords = wrapper.ToDictionary();
        }

        string unlockedJson = PlayerPrefs.GetString(InlockedLevelsKey, "");

        if (string.IsNullOrEmpty(unlockedJson) == false)
        {
            var wrapper = JsonUtility.FromJson<UnlockedLevelsWrapper>(unlockedJson);

            if (wrapper != null)
                _unlockedLevels = new HashSet<int>(wrapper.LevelIds);
        }

        Debug.Log($"Загружено {_levelRecords.Count} рекордов, {_unlockedLevels.Count} разблокированных уровней");
    }

    private void SaveProgress()
    {
        var recordsWrapper = new LevelRecordsWrapper(_levelRecords);
        PlayerPrefs.SetString(ProgressKey, JsonUtility.ToJson(recordsWrapper));

        var unlockedWrapper = new UnlockedLevelsWrapper(_unlockedLevels);
        PlayerPrefs.SetString(InlockedLevelsKey, JsonUtility.ToJson(unlockedWrapper));

        PlayerPrefs.Save();
    }

    [System.Serializable]
    private class LevelRecordsWrapper
    {
        public List<LevelRecordData> Records = new List<LevelRecordData>();

        public LevelRecordsWrapper(Dictionary<int, LevelRecord> records)
        {
            foreach (var kvp in records)
                Records.Add(new LevelRecordData { LevelId = kvp.Key, Record = kvp.Value });
        }

        public Dictionary<int, LevelRecord> ToDictionary()
        {
            var dict = new Dictionary<int, LevelRecord>();

            foreach (var recordData in Records)
                dict[recordData.LevelId] = recordData.Record;

            return dict;
        }
    }

    [System.Serializable]
    private class LevelRecordData
    {
        public int LevelId;
        public LevelRecord Record;
    }

    [System.Serializable]
    private class UnlockedLevelsWrapper
    {
        public List<int> LevelIds = new List<int>();

        public UnlockedLevelsWrapper(HashSet<int> levelIds)
        {
            LevelIds = new List<int>(levelIds);
        }
    }
}