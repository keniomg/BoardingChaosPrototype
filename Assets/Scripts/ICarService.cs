using System.Collections.Generic;
using UnityEngine;

public interface ICarService
{
    void Initialize();
    void Cleanup();

    Car CreateCar(PassengerType type, Vector3 position);
    void RemoveCar(Car car);
    Car GetFirstCar();
    List<Car> GetAllCars();
    bool IsFirstInQueue(Car car);
    void OnCarLeft(Car car);
    void UpdateQueuePositions();
}