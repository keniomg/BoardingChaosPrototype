using UnityEngine;
using System.Collections.Generic;

public interface IPathfindingService
{
    void InitializeGrid(int width, int height, bool[,] walkableGrid);
    bool IsPathAvailable(Vector2Int start, Vector2Int end);
    List<Vector2Int> FindPath(Vector2Int start, Vector2Int end);
    List<Vector3> ConvertPathToWorldPositions(List<Vector2Int> gridPath, float yPosition = 0f);
    bool IsPositionWalkable(Vector2Int position);
    void SetPositionWalkable(Vector2Int position, bool walkable);
}