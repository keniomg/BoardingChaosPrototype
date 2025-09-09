using UnityEngine;
using System.Threading.Tasks;

public interface IPassengerService
{
    Passenger CreatePassenger(PassengerType type, Vector2Int gridPosition, Vector3 worldPosition);
    Task<bool> MovePassengerToCar(Passenger passenger, Car car);
    bool CanPassengerReachCar(Passenger passenger, Car car);
    Passenger GetPassengerAtPosition(Vector2Int gridPosition);
    void RemovePassenger(Passenger passenger);
    void Cleanup();
}