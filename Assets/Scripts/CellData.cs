using System;
using UnityEngine;

[Serializable]
public class CellData
{
    public const float CellSize = 1f;
    public const float CellHeight = 0.15f;

    public Vector2Int GridPosition { get; private set; }
    public Vector3 WorldPosition { get; private set; }
    public CellContentType ContentType { get; private set; }

    public void SetGridPosition(int x, int y)
    {
        GridPosition = new Vector2Int(x, y);
    }
}
