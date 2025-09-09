using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    public const int GridWidth = 4;
    public const int GridHeight = 8;

    public string LevelName;
    public int InitialMoves = 20;
    public int TargetScore = 1000;

    [SerializeField] private CellData[] _grid = new CellData[GridWidth * GridHeight];

    public CellData this[int x, int y]
    {
        get => _grid[y * GridWidth + x];
        set => _grid[y * GridWidth + x] = value;
    }

    public CellData this[Vector2Int gridPos]
    {
        get => _grid[gridPos.y * GridWidth + gridPos.x];
        set => _grid[gridPos.y * GridWidth + gridPos.x] = value;
    }

    private void OnEnable()
    {
        if (_grid.Length != GridWidth * GridHeight)
            _grid = new CellData[GridWidth * GridHeight];

        for (int y = 0; y < GridHeight; y++)
        {
            for (int x = 0; x < GridWidth; x++)
            {
                int index = y * GridWidth + x;

                if (_grid[index] == null)
                    _grid[index] = new CellData();

                _grid[index].GridPosition = new Vector2Int(x, y);
            }
        }
    }
}