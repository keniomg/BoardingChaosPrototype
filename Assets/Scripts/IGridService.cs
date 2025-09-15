using UnityEngine;
using System.Collections.Generic;

public interface IGridService
{
    void InitializeGrid(int width, int height);
    bool IsCellWalkable(Vector2Int cellPosition);
    bool IsCellOccupied(Vector2Int cellPosition);
    void SetCellWalkable(Vector2Int cellPosition, bool walkable);
    void SetCellOccupied(Vector2Int cellPosition, bool occupied);
    void ClearAllOccupancies();
    Vector2Int WorldToGridPosition(Vector3 worldPosition);
    Vector3 GridToWorldPosition(Vector2Int gridPosition);
    Vector3 GridToWorldPositionCenter(Vector2Int gridPosition);
    List<Vector2Int> GetWalkableNeighbors(Vector2Int cellPosition);
    bool IsPositionValid(Vector2Int cellPosition);
    int GridWidth { get; }
    int GridHeight { get; }
    float CellSize { get; }
}
