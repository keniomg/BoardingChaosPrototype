using UnityEngine;
using System.Threading.Tasks;

public class Car
{
    public PassengerType RequiredPassengerType { get; private set; }
    public Vector3 WorldPosition { get; private set; }
    public GameObject VisualObject { get; private set; }
    public bool IsWaiting { get; private set; } = true;

    private readonly ICarService _carService;

    public Car(PassengerType passengerType, Vector3 position, int queuePosition, ICarService carService)
    {
        RequiredPassengerType = passengerType;
        WorldPosition = position;
        _carService = carService;
        VisualObject = CreateVisualObject();
    }

    public bool CanAcceptPassenger(Passenger passenger)
    {
        return IsWaiting && passenger.Type == RequiredPassengerType;
    }

    public bool AcceptPassenger(Passenger passenger)
    {
        if (!CanAcceptPassenger(passenger))
            return false;

        IsWaiting = false;
        passenger.EnterCar(this);
        DriveAway();

        return true;
    }

    private async void DriveAway()
    {
        await SmoothMove(VisualObject.transform, WorldPosition + Vector3.right * 10f, 2.0f);

        if (VisualObject != null)
        {
            Object.Destroy(VisualObject);
        }

        (_carService as CarService)?.OnCarLeft(this);
    }

    public async Task MoveInQueue(Vector3 newPosition)
    {
        WorldPosition = newPosition;
        await SmoothMove(VisualObject.transform, newPosition, 0.5f);
    }

    private async Task SmoothMove(Transform transform, Vector3 target, float duration)
    {
        float elapsed = 0f;
        Vector3 startPos = transform.position;

        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(startPos, target, elapsed / duration);
            elapsed += Time.deltaTime;
            await Task.Yield();
        }

        transform.position = target;
    }

    private GameObject CreateVisualObject()
    {
        var car = GameObject.CreatePrimitive(PrimitiveType.Cube);
        car.transform.position = WorldPosition;
        car.transform.localScale = new Vector3(1.2f, 0.8f, 2f);
        car.GetComponent<Renderer>().material.color = GetCarColor(RequiredPassengerType);

        return car;
    }

    private Color GetCarColor(PassengerType type)
    {
        switch (type)
        {
            case PassengerType.Red: 
                return new Color(0.8f, 0.2f, 0.2f);

            case PassengerType.Blue: 
                return new Color(0.2f, 0.4f, 0.8f);

            default: 
                return Color.white;
        }
    }
}