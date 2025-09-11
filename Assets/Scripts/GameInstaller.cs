using Zenject;
using UnityEngine;
using DG.Tweening.Core.Easing;

[CreateAssetMenu(fileName = "GameInstaller", menuName = "Game/Game Installer")]
public class GameInstaller : ScriptableObjectInstaller<GameInstaller>
{
    [SerializeField] private RoadConfiguration _roadConfig;
    [SerializeField] private LevelData _testLevel;

    public override void InstallBindings()
    {
        // Биндим конфиги
        Container.BindInstance(_roadConfig).IfNotBound();
        Container.BindInstance(_testLevel).IfNotBound();

        // Основные сервисы
        Container.BindInterfacesAndSelfTo<ILevelLoaderService>().FromMethod(CreateLevelService).AsSingle();
        Container.BindInterfacesAndSelfTo<IPathfindingService>().AsSingle();
        Container.BindInterfacesAndSelfTo<ICarService>().AsSingle();
        Container.BindInterfacesAndSelfTo<IPassengerService>().AsSingle();

        // Новые сервисы
        Container.BindInterfacesAndSelfTo<ICurrencyService>().AsSingle();
        Container.BindInterfacesAndSelfTo<IProgressService>().AsSingle();
        Container.BindInterfacesAndSelfTo<IGameStateService>().AsSingle();
        Container.BindInterfacesAndSelfTo<ICoinService>().AsSingle();
        Container.BindInterfacesAndSelfTo<IEnhancedInputService>().AsSingle();
        Container.BindInterfacesAndSelfTo<IUIService>().AsSingle();
        Container.BindInterfacesAndSelfTo<ILevelManagerService>().AsSingle();
        Container.BindInterfacesAndSelfTo<IMenuNavigationService>().AsSingle();
        Container.BindInterfacesAndSelfTo<ILevelService>().AsSingle();
        Container.BindInterfacesAndSelfTo<ISwapService>().AsSingle();
        Container.BindInterfacesAndSelfTo<MenuService>().AsSingle();

        // UI контроллеры
        Container.Bind<MenuUIController>().FromComponentInHierarchy().AsSingle();
        Container.Bind<ResetLevelButton>().FromComponentInHierarchy().AsSingle();
        Container.Bind<SwapButton>().FromComponentsInHierarchy().AsTransient();

        // Геймменеджер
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