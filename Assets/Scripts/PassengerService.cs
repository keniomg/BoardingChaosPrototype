using UnityEngine;
using System.Collections.Generic;
using Zenject;
using System.Threading.Tasks;

public class PassengerService : IPassengerService, IInitializable
{
    [Inject] private readonly ILevelLoaderService _levelService;
    [Inject] private readonly IPathfindingService _pathfindingService;
    [Inject] private readonly ICarService _carService;
    [Inject] private readonly DiContainer _container;

    private List<Passenger> _activePassengers = new List<Passenger>();
    private Dictionary<Vector2Int, Passenger> _passengerPositionMap = new Dictionary<Vector2Int, Passenger>();

    public void Initialize() { }

    public Passenger CreatePassenger(PassengerType type, Vector2Int gridPosition, Vector3 worldPosition)
    {
        if (_passengerPositionMap.ContainsKey(gridPosition))
            return _passengerPositionMap[gridPosition];

        var passenger = _container.Instantiate<Passenger>(new object[] { type, gridPosition, worldPosition });
        _activePassengers.Add(passenger);
        _passengerPositionMap[gridPosition] = passenger;

        return passenger;
    }

    public bool CanPassengerReachCar(Passenger passenger, Car car)
    {
        if (passenger == null || car == null)
            return false;

        if (passenger.Type != car.RequiredPassengerType)
            return false;

        var path = _pathfindingService.FindPath(passenger.WorldPosition, car.WorldPosition);
        bool canReach = path != null && path.Count > 0;

        return canReach;
    }

    public async Task<bool> MovePassengerToCar(Passenger passenger, Car car)
    {
        if (CanPassengerReachCar(passenger, car) == false)
            return false;

        if (passenger.IsMoving)
        {
            return false;
        }

        var path = _pathfindingService.FindPath(passenger.WorldPosition, car.WorldPosition);

        if (path == null || path.Count == 0)
            return false;

        _passengerPositionMap.Remove(passenger.GridPosition);

        try
        {
            await passenger.MoveAlongPath(path);

            var finalGridPos = _levelService.WorldToGridPosition(passenger.WorldPosition);
            _passengerPositionMap[finalGridPos] = passenger;

            bool accepted = car.AcceptPassenger(passenger);

            if (accepted)
            {
                RemovePassenger(passenger);

                return true;
            }
            else
            {
                return false;
            }
        }
        catch (System.Exception ex)
        {
            return false;
        }
    }

    public Passenger GetPassengerAtPosition(Vector2Int gridPosition)
    {
        _passengerPositionMap.TryGetValue(gridPosition, out var passenger);

        return passenger;
    }

    public void RemovePassenger(Passenger passenger)
    {
        if (passenger == null)
            return;

        _activePassengers.Remove(passenger);
        _passengerPositionMap.Remove(passenger.GridPosition);

        passenger.Dispose();
    }

    public void UpdatePassengerPosition(Passenger passenger, Vector2Int oldPosition, Vector2Int newPosition)
    {
        if (_passengerPositionMap.ContainsKey(oldPosition))
            _passengerPositionMap.Remove(oldPosition);

        _passengerPositionMap[newPosition] = passenger;
    }

    public List<Passenger> GetAllPassengers()
    {
        return new List<Passenger>(_activePassengers);
    }

    public List<Passenger> GetPassengersOfType(PassengerType type)
    {
        return _activePassengers.FindAll(passenger => passenger.Type == type);
    }

    public void Cleanup()
    {
        foreach (var passenger in _activePassengers.ToArray())
            RemovePassenger(passenger);

        _activePassengers.Clear();
        _passengerPositionMap.Clear();
    }
}