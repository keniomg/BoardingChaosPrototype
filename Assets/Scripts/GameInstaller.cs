using Zenject;
using UnityEngine;

[CreateAssetMenu(fileName = "GameInstaller", menuName = "Game/Game Installer")]
public class GameInstaller : ScriptableObjectInstaller<GameInstaller>
{
    [SerializeField] private RoadConfiguration _roadConfig;
    [SerializeField] private LevelData _testLevel;

    public override void InstallBindings()
    {
        Container.BindInstance(_roadConfig).IfNotBound();
        Container.BindInstance(_testLevel).IfNotBound();

        Container.BindInterfacesAndSelfTo<ILevelLoaderService>().FromMethod(CreateLevelService).AsSingle();
        Container.BindInterfacesAndSelfTo<IPathfindingService>().AsSingle();
        Container.BindInterfacesAndSelfTo<ICarService>().AsSingle();
        Container.BindInterfacesAndSelfTo<IPassengerService>().AsSingle();

        Container.BindInterfacesAndSelfTo<Game>().AsSingle().NonLazy();
    }

    private ILevelLoaderService CreateLevelService(InjectContext context)
    {
        var levelData = context.Container.Resolve<LevelData>();
        var levelService = new LevelLoaderService();
        levelService.LoadLevel(levelData);
        return levelService;
    }
}