using System;
using UnityEngine;
using Zenject;

public class SwapService : ISwapService, IInitializable
{
    public event Action OnSwapPerformed;
    public bool CanSwap { get; private set; } = true;

    private readonly IPassengerService _passengerService;
    private readonly ILevelLoaderService _levelService;

    public SwapService(IPassengerService passengerService, ILevelLoaderService levelService)
    {
        _passengerService = passengerService;
        _levelService = levelService;
    }

    public void Initialize()
    {
        CanSwap = true;
    }

    public void SwapPassengers(Passenger passenger1, Passenger passenger2)
    {
        if (!CanSwap || passenger1 == null || passenger2 == null) return;

        // Меняем цвета пассажиров
        var tempType = passenger1.Type;
        passenger1.ChangeType(passenger2.Type);
        passenger2.ChangeType(tempType);

        OnSwapPerformed?.Invoke();
        CanSwap = false;

        Debug.Log($"Пассажиры поменялись цветами: {passenger1.Type} ↔ {passenger2.Type}");
    }

    public void SwapChairs(Chair chair1, Chair chair2)
    {
        if (!CanSwap || chair1 == null || chair2 == null) return;

        // Меняем пассажиров между креслами
        var tempPassenger = chair1.Passenger;
        chair1.AssignPassenger(chair2.Passenger);
        chair2.AssignPassenger(tempPassenger);

        OnSwapPerformed?.Invoke();
        CanSwap = false;

        Debug.Log($"Кресла поменялись пассажирами");
    }

    public void ResetSwap()
    {
        CanSwap = true;
    }
}