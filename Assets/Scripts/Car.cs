using UnityEngine;
using System.Threading.Tasks;
using DG.Tweening;

public class Car
{
    public PassengerType RequiredPassengerType { get; private set; }
    public Vector3 WorldPosition { get; private set; }
    public GameObject VisualObject { get; private set; }
    public bool IsWaiting { get; private set; } = true;

    private Tween _driveTween;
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

    public async void DriveAway()
    {
        var targetPosition = WorldPosition + Vector3.right * 10f;

        var completionSource = new TaskCompletionSource<bool>();

        _driveTween = VisualObject.transform.DOMove(targetPosition, 2.0f)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() =>
            {
                if (VisualObject != null)
                {
                    GameObject.Destroy(VisualObject);
                }
                completionSource.SetResult(true);
            });

        await completionSource.Task;
        (_carService as CarService)?.OnCarLeft(this);
    }

    public Task MoveInQueue(Vector3 newPosition)
    {
        WorldPosition = newPosition;

        _driveTween?.Kill();

        var completionSource = new TaskCompletionSource<bool>();

        _driveTween = VisualObject.transform.DOMove(newPosition, 0.5f)
            .SetEase(Ease.OutSine)
            .OnComplete(() => completionSource.SetResult(true));

        return completionSource.Task;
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