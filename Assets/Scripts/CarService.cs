using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class CarService : ICarService, IInitializable
{
    [Inject] private readonly RoadConfiguration _roadConfig;
    [Inject] private readonly DiContainer _container;

    private List<Car> _carsInQueue = new();
    private List<Car> _activeCars = new();

    public void Initialize()
    {
        InitializeCarQueue();
    }

    private void InitializeCarQueue()
    {
        for (int i = 0; i < _roadConfig.MaxCarsInQueue; i++)
            AddCarToQueue();
    }

    private void AddCarToQueue()
    {
        var randomType = (PassengerType)UnityEngine.Random.Range(1, Enum.GetValues(typeof(PassengerType)).Length);
        Vector3 position = _roadConfig.GetQueuePosition(_carsInQueue.Count);

        var car = _container.Instantiate<Car>(new object[] { randomType, position, _carsInQueue.Count });
        _carsInQueue.Add(car);
        _activeCars.Add(car);
    }

    public Car GetFirstCar()
    {
        return _carsInQueue.FirstOrDefault();
    }

    public bool TryAcceptPassenger(Passenger passenger)
    {
        var firstCar = GetFirstCar();

        if (firstCar != null && firstCar.CanAcceptPassenger(passenger))
        {
            firstCar.AcceptPassenger(passenger);

            return true;
        }

        return false;
    }

    public void OnCarLeft(Car car)
    {
        _activeCars.Remove(car);
        _carsInQueue.Remove(car);
        UpdateQueuePositions();
        AddCarToQueue();
    }

    private void UpdateQueuePositions()
    {
        for (int i = 0; i < _carsInQueue.Count; i++)
        {
            var car = _carsInQueue[i];
            car.MoveInQueue(_roadConfig.GetQueuePosition(i));
        }
    }

    public void Cleanup()
    {
        foreach (var car in _activeCars.ToList())
        {
            if (car.VisualObject != null)
                GameObject.Destroy(car.VisualObject);
        }

        _activeCars.Clear();
        _carsInQueue.Clear();
    }
}