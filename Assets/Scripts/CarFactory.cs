using UnityEngine;
using Zenject;

public class CarFactory : IFactory<PassengerType, Vector3, Car>
{
    private readonly DiContainer _container;
    private readonly CarView _prefab;
    private readonly ICarService _carService;

    public CarFactory(DiContainer container, CarView prefab, ICarService carService)
    {
        _container = container;
        _prefab = prefab;
        _carService = carService;
    }

    public Car Create(PassengerType passengerType, Vector3 position)
    {
        var car = new Car(passengerType, position, _carService);

        // Создаем view через DI контейнер
        var view = _container.InstantiatePrefabForComponent<CarView>(_prefab);
        view.Initialize(passengerType, position);

        car.View = view;

        return car;
    }
}