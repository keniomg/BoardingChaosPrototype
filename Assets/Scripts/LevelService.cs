using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

public class LevelService : ILevelService
{
    public bool IsLevelLoaded { get; private set; }

    private List<Chair> _chairs = new List<Chair>();
    private List<Car> _cars = new List<Car>();
    private List<Passenger> _passengers = new List<Passenger>();

    private readonly IPathfindingService _pathfindingService;
    private readonly IGridService _gridService;
    private readonly IChairMovementService _chairMovementService;
    private readonly Dictionary<ChairView, Chair> _chairViewToChairMap = new Dictionary<ChairView, Chair>();

    private bool _isProcessingMovement = false;

    [Inject]
    public LevelService(IPathfindingService pathfindingService, IGridService gridService, IChairMovementService chairMovementService)
    {
        _pathfindingService = pathfindingService;
        _gridService = gridService;
        _chairMovementService = chairMovementService;
    }

    public void LoadLevel(LevelData levelData)
    {
        if (IsLevelLoaded)
            UnloadLevel();

        _gridService.InitializeGrid(LevelData.GridWidth, LevelData.GridHeight);

        CreateLevelObjects(levelData);

        IsLevelLoaded = true;
    }

    public void UnloadLevel()
    {
        if (IsLevelLoaded == false)
            return;

        // Очищаем все объекты уровня
        foreach (var chair in _chairs)
            chair.Dispose();

        foreach (var car in _cars)
            car.Dispose();

        foreach (var passenger in _passengers)
            passenger.Dispose();

        _chairs.Clear();
        _cars.Clear();
        _passengers.Clear();
        _chairViewToChairMap.Clear();

        _gridService.ClearAllOccupancies();

        IsLevelLoaded = false;
    }

    private void CreateLevelObjects(LevelData levelData)
    {
        // Здесь должна быть логика создания объектов из LevelData
        // Пока заглушка - объекты будут создаваться через фабрики
    }

    public void RegisterChair(Chair chair, ChairView chairView)
    {
        _chairs.Add(chair);
        _chairViewToChairMap[chairView] = chair;

        var gridPos = _gridService.WorldToGridPosition(chair.WorldPosition);
        _gridService.SetCellOccupied(gridPos, true);
    }

    public Chair GetChairByView(ChairView chairView)
    {
        return _chairViewToChairMap.TryGetValue(chairView, out var chair) ? chair : null;
    }

    public Car GetFirstCar()
    {
        return _cars.Count > 0 ? _cars[0] : null;
    }

    public List<Car> GetAllCars()
    {
        return new List<Car>(_cars);
    }

    public bool CanInteract()
    {
        return !_isProcessingMovement;
    }

    public void OnChairSelected(Chair chair)
    {
        if (CanInteract() == false)
            return;

        _chairMovementService.HighlightAvailableMoves(chair);
    }

    public void OnChairDeselected()
    {
        _chairMovementService.ClearHighlights();
    }

    public async Task<bool> TryProcessChairMovement(Chair chair, Vector2Int targetPosition)
    {
        if (CanInteract() == false)
            return false;

        var success = await _chairMovementService.MoveChair(chair, targetPosition);

        if (success)
            await ProcessAutomaticPassengerMovement();

        return success;
    }

    public async Task ProcessAutomaticPassengerMovement()
    {
        if (_isProcessingMovement)
            return;

        _isProcessingMovement = true;

        try
        {
            var movingPassengers = new List<(Passenger, Car, List<Vector3>)>();

            foreach (var passenger in _passengers)
            {
                if (passenger.IsSitting)
                {
                    var car = FindCarForPassenger(passenger);

                    if (car != null && CanReachCar(passenger, car))
                    {
                        var path = CalculatePathToCar(passenger, car);

                        if (path != null && path.Count > 0)
                            movingPassengers.Add((passenger, car, path));
                    }
                }
            }

            foreach (var (passenger, car, path) in movingPassengers)
            {
                var chair = FindChairWithPassenger(passenger);

                if (chair != null)
                {
                    chair.RemovePassenger();
                    await passenger.MoveAlongPath(path);

                    if (car.AcceptPassenger(passenger))
                    {
                        _passengers.Remove(passenger);
                        passenger.Dispose();
                    }
                }
            }
        }
        finally
        {
            _isProcessingMovement = false;
        }
    }

    private bool CanReachCar(Passenger passenger, Car car)
    {
        var startPos = _gridService.WorldToGridPosition(passenger.WorldPosition);
        var endPos = _gridService.WorldToGridPosition(car.WorldPosition);

        return _pathfindingService.IsPathAvailable(startPos, endPos);
    }

    private List<Vector3> CalculatePathToCar(Passenger passenger, Car car)
    {
        var startGridPos = _gridService.WorldToGridPosition(passenger.WorldPosition);
        var endGridPos = _gridService.WorldToGridPosition(car.WorldPosition);

        var gridPath = _pathfindingService.FindPath(startGridPos, endGridPos);

        if (gridPath == null)
            return null;

        return _pathfindingService.ConvertPathToWorldPositions(gridPath, passenger.WorldPosition.y);
    }

    private Chair FindChairWithPassenger(Passenger passenger)
    {
        return _chairs.Find(chair => chair.Passenger == passenger);
    }

    private Car FindCarForPassenger(Passenger passenger)
    {
        return _cars.Find(car =>
            car.CanAcceptPassenger(passenger) &&
            car.IsFirstInQueue
        );
    }
}