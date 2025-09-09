using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LevelLoaderService : ILevelLoaderService
{
    public LevelData CurrentLevel { get; private set; }
    public CellData[,] Grid { get; private set; }
    public float CellSize { get; private set; } = 1.0f;
    public Vector3 GridOrigin { get; private set; } = Vector3.zero;

    public event System.Action<Vector2Int> OnCellContentChanged;

    private DiContainer _container;

    public void Initialize(DiContainer container)
    {
        _container = container;
    }

    public void LoadLevel(LevelData levelData)
    {
        CurrentLevel = levelData;
        InitializeGrid();
        CalculateWorldPositions();
    }

    private void InitializeGrid()
    {
        Grid = new CellData[LevelData.GridWidth, LevelData.GridHeight];

        for (int y = 0; y < LevelData.GridHeight; y++)
        {
            for (int x = 0; x < LevelData.GridWidth; x++)
            {
                Grid[x, y] = CurrentLevel[x, y];
                Grid[x, y].GridPosition = new Vector2Int(x, y);
            }
        }
    }

    private void CalculateWorldPositions()
    {
        for (int y = 0; y < LevelData.GridHeight; y++)
        {
            for (int z = 0; z < LevelData.GridWidth; z++)
            {
                Vector3 worldPosition = new Vector3(
                    z * CellSize + CellSize / 2f,
                    CellData.CellHeight,
                    y * CellSize + CellSize / 2f
                ) + GridOrigin;

                Grid[z, y].WorldPosition = worldPosition;
            }
        }
    }

    public Vector3 GetWorldPosition(Vector2Int gridPosition)
    {
        return IsValidGridPosition(gridPosition) ?
            Grid[gridPosition.x, gridPosition.y].WorldPosition :
            Vector3.zero;
    }

    public Vector2Int WorldToGridPosition(Vector3 worldPosition)
    {
        Vector3 localPos = worldPosition - GridOrigin;
        int x = Mathf.FloorToInt(localPos.x / CellSize);
        int z = Mathf.FloorToInt(localPos.z / CellSize);

        return new Vector2Int(x, z);
    }

    public List<Vector3> GridToWorldPath(List<Vector2Int> gridPath)
    {
        List<Vector3> worldPath = new();

        foreach (var gridPos in gridPath)
            worldPath.Add(GetWorldPosition(gridPos));

        return worldPath;
    }

    public bool IsValidGridPosition(Vector2Int gridPosition)
    {
        return gridPosition.x >= 0 && gridPosition.x < LevelData.GridWidth &&
               gridPosition.y >= 0 && gridPosition.y < LevelData.GridHeight;
    }

    public bool IsCellWalkable(Vector2Int gridPosition)
    {
        if (IsValidGridPosition(gridPosition) == false)
            return false;

        CellData cell = Grid[gridPosition.x, gridPosition.y];

        return cell.ContentType != CellContentType.Chair;
    }

    public CellData this[Vector2Int gridPos]
    {
        get => IsValidGridPosition(gridPos) ? Grid[gridPos.x, gridPos.y] : null;
        set
        {
            if (IsValidGridPosition(gridPos))
            {
                Grid[gridPos.x, gridPos.y] = value;
                OnCellContentChanged?.Invoke(gridPos);
            }
        }
    }
}