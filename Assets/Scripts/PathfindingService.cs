using UnityEngine;
using System.Collections.Generic;
using Zenject;
using System;
using System.Linq;

public class PathfindingService : IPathfindingService, IInitializable
{
    private int _gridWidth;
    private int _gridHeight;
    private bool[,] _walkableGrid;
    private readonly IGridService _gridService;

    // Направления движения: вверх, вправо, вниз, влево
    private static readonly Vector2Int[] Directions =
    {
        new Vector2Int(0, 1),    // Вверх
        new Vector2Int(1, 0),    // Вправо
        new Vector2Int(0, -1),   // Вниз
        new Vector2Int(-1, 0)    // Влево
    };

    public PathfindingService(IGridService gridService)
    {
        _gridService = gridService;
    }

    public void Initialize()
    {
        Debug.Log("PathfindingService initialized");
    }

    public bool IsPositionWalkable(Vector2Int position)
    {
        return _gridService.IsPositionValid(position) &&
               _gridService.IsCellWalkable(position) &&
               !_gridService.IsCellOccupied(position);
    }

    public void SetPositionWalkable(Vector2Int position, bool walkable)
    {
        _gridService.SetCellWalkable(position, walkable);
    }

    public void InitializeGrid(int width, int height, bool[,] walkableGrid = null)
    {
        _gridWidth = width;
        _gridHeight = height;

        if (walkableGrid != null && walkableGrid.GetLength(0) == width && walkableGrid.GetLength(1) == height)
        {
            _walkableGrid = walkableGrid;
        }
        else
        {
            // Создаем полностью проходимую сетку по умолчанию
            _walkableGrid = new bool[width, height];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    _walkableGrid[x, y] = true;
                }
            }
        }
    }

    public bool IsPathAvailable(Vector2Int start, Vector2Int end)
    {
        return FindPath(start, end) != null;
    }

    public List<Vector2Int> FindPath(Vector2Int start, Vector2Int end)
    {
        if (!IsPositionValid(start) || !IsPositionValid(end))
            return null;

        if (!IsPositionWalkable(start) || !IsPositionWalkable(end))
            return null;

        if (start == end)
            return new List<Vector2Int> { start };

        var openSet = new HashSet<Vector2Int> { start };
        var closedSet = new HashSet<Vector2Int>();

        var gScore = new Dictionary<Vector2Int, float>();
        var fScore = new Dictionary<Vector2Int, float>();
        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();

        // Инициализируем стартовые значения
        gScore[start] = 0;
        fScore[start] = HeuristicCost(start, end);

        while (openSet.Count > 0)
        {
            var current = openSet.OrderBy(pos => fScore.ContainsKey(pos) ? fScore[pos] : float.MaxValue).First();

            if (current == end)
            {
                return ReconstructPath(cameFrom, current);
            }

            openSet.Remove(current);
            closedSet.Add(current);

            foreach (var neighbor in GetNeighbors(current))
            {
                if (closedSet.Contains(neighbor))
                    continue;

                if (!IsPositionWalkable(neighbor))
                    continue;

                var tentativeGScore = gScore[current] + GetDistance(current, neighbor);

                if (!openSet.Contains(neighbor))
                {
                    openSet.Add(neighbor);
                }
                else if (tentativeGScore >= gScore[neighbor])
                {
                    continue;
                }

                cameFrom[neighbor] = current;
                gScore[neighbor] = tentativeGScore;
                fScore[neighbor] = gScore[neighbor] + HeuristicCost(neighbor, end);
            }
        }

        // Путь не найден
        return null;
    }

    public List<Vector3> ConvertPathToWorldPositions(List<Vector2Int> gridPath, float yPosition = 0f)
    {
        if (gridPath == null)
            return null;

        var worldPath = new List<Vector3>();

        foreach (var gridPos in gridPath)
        {
            worldPath.Add(new Vector3(gridPos.x + 0.5f, yPosition, gridPos.y + 0.5f));
        }

        return worldPath;
    }

    private List<Vector2Int> ReconstructPath(Dictionary<Vector2Int, Vector2Int> cameFrom, Vector2Int current)
    {
        var path = new List<Vector2Int> { current };

        while (cameFrom.ContainsKey(current))
        {
            current = cameFrom[current];
            path.Insert(0, current);
        }

        return path;
    }

    private IEnumerable<Vector2Int> GetNeighbors(Vector2Int position)
    {
        foreach (var direction in Directions)
        {
            var neighbor = position + direction;
            if (IsPositionValid(neighbor))
            {
                yield return neighbor;
            }
        }
    }

    private bool IsPositionValid(Vector2Int position)
    {
        return position.x >= 0 && position.x < _gridWidth &&
               position.y >= 0 && position.y < _gridHeight;
    }

    private float HeuristicCost(Vector2Int a, Vector2Int b)
    {
        // Манхэттенское расстояние
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    private float GetDistance(Vector2Int a, Vector2Int b)
    {
        // Евклидово расстояние
        return Vector2Int.Distance(a, b);
    }
}