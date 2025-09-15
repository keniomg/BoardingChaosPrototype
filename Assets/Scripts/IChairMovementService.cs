using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public interface IChairMovementService
{
    Task<bool> MoveChair(Chair chair, Vector2Int newGridPosition);
    bool CanMoveChair(Chair chair, Vector2Int newGridPosition);
    List<Vector2Int> GetAvailableMoves(Chair chair);
    void HighlightAvailableMoves(Chair chair);
    void ClearHighlights();
}
