using UnityEngine;
using System.Collections.Generic;
using Zenject;

public class GridService : IGridService, IInitializable
{
    public int GridWidth { get; private set; }
    public int GridHeight { get; private set; }
    public float CellSize { get; private set; }

    private bool[,] _walkableGrid;
    private bool[,] _occupancyGrid;

    // Направления для поиска соседей
    private static readonly Vector2Int[] NeighborDirections =
    {
        new Vector2Int(0, 1),    // Север
        new Vector2Int(1, 0),    // Восток
        new Vector2Int(0, -1),   // Юг
        new Vector2Int(-1, 0)    // Запад
    };

    public void Initialize() { }

    public void InitializeGrid(int width, int height)
    {
        GridWidth = width;
        GridHeight = height;
        CellSize = CellData.CellSize;

        _walkableGrid = new bool[width, height];
        _occupancyGrid = new bool[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                _walkableGrid[x, y] = true;
                _occupancyGrid[x, y] = false;
            }
        }
    }

    public bool IsCellWalkable(Vector2Int cellPosition)
    {
        if (IsPositionValid(cellPosition) == false)
            return false;

        return _walkableGrid[cellPosition.x, cellPosition.y];
    }

    public bool IsCellOccupied(Vector2Int cellPosition)
    {
        if (IsPositionValid(cellPosition) == false)
            return true;

        return _occupancyGrid[cellPosition.x, cellPosition.y];
    }

    public void SetCellWalkable(Vector2Int cellPosition, bool walkable)
    {
        if (IsPositionValid(cellPosition))
        {
            _walkableGrid[cellPosition.x, cellPosition.y] = walkable;
        }
    }

    public void SetCellOccupied(Vector2Int cellPosition, bool occupied)
    {
        if (IsPositionValid(cellPosition))
        {
            _occupancyGrid[cellPosition.x, cellPosition.y] = occupied;
        }
    }

    public Vector2Int WorldToGridPosition(Vector3 worldPosition)
    {
        int gridX = Mathf.FloorToInt(worldPosition.x / CellSize);
        int gridY = Mathf.FloorToInt(worldPosition.z / CellSize); // Используем Z вместо Y для 2D сетки

        return new Vector2Int(gridX, gridY);
    }

    public Vector3 GridToWorldPosition(Vector2Int gridPosition)
    {
        if (IsPositionValid(gridPosition) == false)
            return Vector3.zero;

        float worldX = gridPosition.x * CellSize;
        float worldZ = gridPosition.y * CellSize;

        return new Vector3(worldX, 0, worldZ);
    }

    public Vector3 GridToWorldPositionCenter(Vector2Int gridPosition)
    {
        if (IsPositionValid(gridPosition) == false)
            return Vector3.zero;

        float worldX = gridPosition.x * CellSize + CellSize * 0.5f;
        float worldZ = gridPosition.y * CellSize + CellSize * 0.5f;

        return new Vector3(worldX, 0, worldZ);
    }

    public List<Vector2Int> GetWalkableNeighbors(Vector2Int cellPosition)
    {
        var neighbors = new List<Vector2Int>();

        if (IsPositionValid(cellPosition) == false)
            return neighbors;

        foreach (var direction in NeighborDirections)
        {
            var neighborPos = cellPosition + direction;

            if (IsPositionValid(neighborPos) &&
                IsCellWalkable(neighborPos) &&
                IsCellOccupied(neighborPos) == false)
            {
                neighbors.Add(neighborPos);
            }
        }

        return neighbors;
    }

    public bool IsPositionValid(Vector2Int cellPosition)
    {
        return cellPosition.x >= 0 && cellPosition.x < GridWidth &&
               cellPosition.y >= 0 && cellPosition.y < GridHeight;
    }

    public void ClearAllOccupancies()
    {
        for (int x = 0; x < GridWidth; x++)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                _occupancyGrid[x, y] = false;
            }
        }
    }
}