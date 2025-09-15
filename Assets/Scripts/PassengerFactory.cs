using UnityEngine;
using Zenject;

public class PassengerFactory : IFactory<PassengerType, Vector2Int, Vector3, Passenger>
{
    private readonly DiContainer _container;
    private readonly PassengerView _prefab;

    public PassengerFactory(DiContainer container, PassengerView prefab)
    {
        _container = container;
        _prefab = prefab;
    }

    public Passenger Create(PassengerType type, Vector2Int gridPos, Vector3 worldPos)
    {
        var passenger = new Passenger(type, gridPos, worldPos);

        // Создаем view через DI контейнер
        var view = _container.InstantiatePrefabForComponent<PassengerView>(_prefab);
        view.Initialize(type, worldPos);

        passenger.View = view;

        return passenger;
    }
}