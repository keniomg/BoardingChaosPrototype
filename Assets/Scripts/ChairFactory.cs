using UnityEngine;
using Zenject;

public class ChairFactory : IFactory<ChairType, Vector2Int, Vector3, bool, Chair>
{
    private readonly DiContainer _container;
    private readonly ChairView _prefab;
    private readonly ILevelService _levelService;

    public ChairFactory(DiContainer container, ChairView prefab, ILevelService levelService)
    {
        _container = container;
        _prefab = prefab;
        _levelService = levelService;
    }

    public Chair Create(ChairType type, Vector2Int gridPos, Vector3 worldPos, bool isStatic)
    {
        var chair = new Chair(type, gridPos, worldPos, isStatic);

        var view = _container.InstantiatePrefabForComponent<ChairView>(_prefab);
        view.Initialize(worldPos, isStatic);

        chair.View = view;
        _levelService.RegisterChair(chair, view);

        return chair;
    }
}