using System.Collections.Generic;
using System;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    public const int GridWidth = 4;
    public const int GridHeight = 8;

    [SerializeField] public int movesForPerfect { get; private set; } = 10;
    [SerializeField] public int movesForGood { get; private set; } = 15;
    [SerializeField] public int movesForOk { get; private set; } = 20;

    public int LevelId { get; private set; }
    public string LevelName { get; private set; }

    [SerializeField] private CellData[] _grid;

    public readonly List<CellData> gridData = new List<CellData>();

    public List<CarData> carsData = new List<CarData>();

    public DateTime creationDate;
    public DateTime lastModified;

    public CellData GetCell(Vector2Int gridPosition)
    {
        return gridData.Find(cell => cell.GridPosition == gridPosition);
    }

    public void SetCell(CellData cellData)
    {
        var index = gridData.FindIndex(cell => cell.GridPosition == cellData.GridPosition);

        if (index >= 0)
        {
            gridData[index] = cellData;
        }
        else
        {
            gridData.Add(cellData);
        }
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

                _grid[index].SetGridPosition(x, y);
            }
        }
    }
}