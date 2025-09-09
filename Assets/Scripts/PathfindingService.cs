using UnityEngine;
using System.Collections.Generic;
using Zenject;
using System;

public class PathfindingService : IPathfindingService, IInitializable
{
    [Inject] private LevelLoaderService _levelService;

    public void Initialize() { }

    public PathfindingService(LevelLoaderService levelService)
    {
        _levelService = levelService;
    }

    public List<Vector3> FindPath(Vector3 startWorldPos, Vector3 targetWorldPos)
    {
        var startGridPos = _levelService.WorldToGridPosition(startWorldPos);
        var targetGridPos = _levelService.WorldToGridPosition(targetWorldPos);

        var gridPath = FindPathAStar(startGridPos, targetGridPos);

        return _levelService.GridToWorldPath(gridPath);
    }

    private List<Vector2Int> FindPathAStar(Vector2Int start, Vector2Int target)
    {
        var openSet = new PriorityQueue<Node>();
        var closedSet = new HashSet<Vector2Int>();
        var cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        var gScore = new Dictionary<Vector2Int, float>();
        var fScore = new Dictionary<Vector2Int, float>();

        gScore[start] = 0;
        fScore[start] = Heuristic(start, target);
        openSet.Enqueue(new Node(start, fScore[start]), fScore[start]);

        while (openSet.Count > 0)
        {
            var current = openSet.Dequeue().Position;

            if (current == target)
                return ReconstructPath(cameFrom, current);

            closedSet.Add(current);

            foreach (var neighbor in GetNeighbors(current))
            {
                if (closedSet.Contains(neighbor) || _levelService.IsCellWalkable(neighbor) == false)
                    continue;

                var tentativeGScore = gScore[current] + Distance(current, neighbor);

                if (gScore.ContainsKey(neighbor) == false || tentativeGScore < gScore[neighbor])
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeGScore;
                    fScore[neighbor] = gScore[neighbor] + Heuristic(neighbor, target);

                    if (openSet.Contains(new Node(neighbor, 0)) == false)
                        openSet.Enqueue(new Node(neighbor, fScore[neighbor]), fScore[neighbor]);
                }
            }
        }

        return new List<Vector2Int>();
    }

    private List<Vector2Int> GetNeighbors(Vector2Int position)
    {
        var neighbors = new List<Vector2Int>();
        var directions = new Vector2Int[]
        {
            new Vector2Int(0, 1),
            new Vector2Int(1, 0),
            new Vector2Int(0, -1),
            new Vector2Int(-1, 0)
        };

        foreach (var dir in directions)
        {
            var neighbor = position + dir;

            if (_levelService.IsValidGridPosition(neighbor))
                neighbors.Add(neighbor);
        }

        return neighbors;
    }

    private float Heuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    private float Distance(Vector2Int a, Vector2Int b)
    {
        return Vector2Int.Distance(a, b);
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

    private class Node : IComparable<Node>
    {
        public Vector2Int Position;
        public float Priority;

        public Node(Vector2Int position, float priority)
        {
            Position = position;
            Priority = priority;
        }

        public int CompareTo(Node other) => Priority.CompareTo(other.Priority);
    }
}