using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class ChairMovementService : IChairMovementService
{
    private readonly IGridService _gridService;
    private readonly List<GameObject> _highlightObjects = new List<GameObject>();

    public ChairMovementService(IGridService gridService)
    {
        _gridService = gridService;
    }

    public List<Vector2Int> GetAvailableMoves(Chair chair)
    {
        var availableMoves = new List<Vector2Int>();

        if (chair.IsStatic)
            return availableMoves;

        var currentPos = _gridService.WorldToGridPosition(chair.WorldPosition);
        var neighbors = _gridService.GetWalkableNeighbors(currentPos);

        foreach (var neighbor in neighbors)
            if (CanMoveChair(chair, neighbor))
                availableMoves.Add(neighbor);

        return availableMoves;
    }

    public async Task<bool> MoveChair(Chair chair, Vector2Int newGridPosition)
    {
        if (CanMoveChair(chair, newGridPosition) == false)
            return false;

        var oldGridPos = _gridService.WorldToGridPosition(chair.WorldPosition);
        _gridService.SetCellOccupied(oldGridPos, false);

        _gridService.SetCellOccupied(newGridPosition, true);

        var newWorldPos = _gridService.GridToWorldPositionCenter(newGridPosition);
        await chair.MoveTo(newGridPosition, newWorldPos);

        return true;
    }

    public bool CanMoveChair(Chair chair, Vector2Int newGridPosition)
    {
        if (chair.IsStatic)
            return false;

        if (_gridService.IsPositionValid(newGridPosition) == false)
            return false;

        if (_gridService.IsCellWalkable(newGridPosition) == false)
            return false;

        if (_gridService.IsCellOccupied(newGridPosition))
            return false;

        return true;
    }

    public void HighlightAvailableMoves(Chair chair)
    {
        ClearHighlights();

        var availableMoves = GetAvailableMoves(chair);

        foreach (var move in availableMoves)
        {
            var worldPos = _gridService.GridToWorldPositionCenter(move);
            CreateHighlight(worldPos);
        }
    }

    public void ClearHighlights()
    {
        foreach (var highlight in _highlightObjects)
            GameObject.Destroy(highlight);

        _highlightObjects.Clear();
    }

    private void CreateHighlight(Vector3 position)
    {
        var highlight = GameObject.CreatePrimitive(PrimitiveType.Quad);
        highlight.transform.position = position + Vector3.up * 0.1f;
        highlight.transform.rotation = Quaternion.Euler(90, 0, 0);
        highlight.transform.localScale = Vector3.one * 0.8f;

        var renderer = highlight.GetComponent<Renderer>();
        renderer.material.color = new Color(0, 1, 0, 0.3f);

        _highlightObjects.Add(highlight);
    }
}