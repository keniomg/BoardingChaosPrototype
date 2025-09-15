using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public class CarService : ICarService, IInitializable
{
    private readonly List<Car> _carsInQueue = new List<Car>();
    private readonly CarFactory _carFactory;

    public CarService(CarFactory carFactory)
    {
        _carFactory = carFactory;
    }

    public void Initialize()
    {
        Debug.Log("CarService initialized");
    }

    public void Cleanup()
    {
        foreach (var car in _carsInQueue)
        {
            car.Dispose();
        }

        _carsInQueue.Clear();

        Debug.Log("CarService cleaned up");
    }

    public Car CreateCar(PassengerType type, Vector3 position)
    {
        var car = _carFactory.Create(type, position);
        _carsInQueue.Add(car);
        UpdateQueuePositions();

        return car;
    }

    public void RemoveCar(Car car)
    {
        if (_carsInQueue.Remove(car))
        {
            car.Dispose();
            UpdateQueuePositions();
        }
    }

    public Car GetFirstCar()
    {
        return _carsInQueue.Count > 0 ? _carsInQueue[0] : null;
    }

    public List<Car> GetAllCars()
    {
        return new List<Car>(_carsInQueue);
    }

    public bool IsFirstInQueue(Car car)
    {
        return _carsInQueue.Count > 0 && _carsInQueue[0] == car;
    }

    public void OnCarLeft(Car car)
    {
        if (_carsInQueue.Remove(car))
        {
            car.Dispose();
            UpdateQueuePositions();
        }
    }

    public async void UpdateQueuePositions()
    {
        for (int i = 0; i < _carsInQueue.Count; i++)
        {
            var car = _carsInQueue[i];
            var newPosition = CalculateQueuePosition(i);

            await car.MoveInQueue(newPosition);
            car.IsFirstInQueue = (i == 0); // Важное правило - только первая машина готова принимать пассажиров
        }
    }

    private Vector3 CalculateQueuePosition(int queueIndex)
    {
        return new Vector3(queueIndex * 3f, 0, 0); // Пример позиционирования в очереди
    }
}