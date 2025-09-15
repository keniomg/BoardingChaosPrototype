using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class Passenger : System.IDisposable
{
    public PassengerType Type { get; private set; }
    public Vector2Int GridPosition { get; private set; }
    public Vector3 WorldPosition { get; private set; }
    public bool IsMoving { get; private set; }
    public bool IsSitting { get; private set; } = true; // Новое свойство

    public PassengerView View { get; set; }

    public Passenger(PassengerType type, Vector2Int gridPos, Vector3 worldPos)
    {
        Type = type;
        GridPosition = gridPos;
        WorldPosition = worldPos;
        IsMoving = false;
        IsSitting = true;
    }

    public void ChangeType(PassengerType newType)
    {
        Type = newType;
        View?.UpdateVisual(Type);
    }

    public async Task MoveToCar(Car car)
    {
        IsSitting = false;
        IsMoving = true;

        try
        {
            // Получаем путь до машины (должен быть рассчитан в LevelService)
            var path = CalculatePathToCar(car);
            await MoveAlongPath(path);

            // Теперь пассажир готов войти в машину
            WorldPosition = car.WorldPosition;
            GridPosition = CalculateGridPosition(car.WorldPosition);
        }
        finally
        {
            IsMoving = false;
        }
    }

    public async Task MoveAlongPath(List<Vector3> path)
    {
        IsMoving = true;

        try
        {
            foreach (var point in path)
            {
                await View.MoveToPoint(point);
                WorldPosition = point;
                GridPosition = CalculateGridPosition(point);
            }
        }
        finally
        {
            IsMoving = false;
        }
    }

    private List<Vector3> CalculatePathToCar(Car car)
    {
        // Здесь должна быть логика расчета пути
        // Пока просто возвращаем прямую линию к машине
        var path = new List<Vector3>
        {
            WorldPosition,
            new Vector3(car.WorldPosition.x, WorldPosition.y, WorldPosition.z),
            car.WorldPosition
        };

        return path;
    }

    private Vector2Int CalculateGridPosition(Vector3 worldPosition)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPosition.x),
            Mathf.FloorToInt(worldPosition.z)
        );
    }

    public void EnterCar()
    {
        IsSitting = false;
        View?.Hide();
    }

    public void Dispose()
    {
        View?.Dispose();
    }
}