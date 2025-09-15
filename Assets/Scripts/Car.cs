using System.Threading.Tasks;
using UnityEngine;

public class Car : System.IDisposable
{
    public PassengerType RequiredPassengerType { get; private set; }
    public Vector3 WorldPosition { get; private set; }
    public bool IsWaiting { get; private set; } = true;
    public bool IsFirstInQueue { get; set; } = false;
    public CarView View { get; set; }

    private readonly ICarService _carService;

    public Car(PassengerType passengerType, Vector3 position, ICarService carService)
    {
        RequiredPassengerType = passengerType;
        WorldPosition = position;
        _carService = carService;
    }

    public bool CanAcceptPassenger(Passenger passenger)
    {
        return IsWaiting && IsFirstInQueue && passenger.Type == RequiredPassengerType;
    }

    public bool AcceptPassenger(Passenger passenger)
    {
        if (CanAcceptPassenger(passenger) == false)
            return false;

        IsWaiting = false;
        passenger.EnterCar();
        DriveAway();

        return true;
    }

    public async void DriveAway()
    {
        await View.DriveAway();
        _carService.OnCarLeft(this);
    }

    public async Task MoveInQueue(Vector3 newPosition)
    {
        WorldPosition = newPosition;
        await View.MoveToPosition(newPosition);
    }

    public void Dispose()
    {
        View?.Dispose();
    }
}