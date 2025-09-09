using UnityEngine;

public interface ILevelLoaderService
{
    LevelData CurrentLevel { get; }
    CellData[,] Grid { get; }
    float CellSize { get; }
    Vector3 GridOrigin { get; }

    Vector3 GetWorldPosition(Vector2Int gridPosition);
    Vector2Int WorldToGridPosition(Vector3 worldPosition);
    bool IsValidGridPosition(Vector2Int gridPosition);
    bool IsCellWalkable(Vector2Int gridPosition);
    void LoadLevel(LevelData levelData);
}
