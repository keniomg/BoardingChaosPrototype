using UnityEngine;
using System.Threading.Tasks;
using Zenject;
using System.Collections.Generic;

public class Game : IInitializable, ITickable
{
    private readonly ILevelLoaderService _levelService;
    private readonly IPassengerService _passengerService;
    private readonly ICarService _carService;
    private readonly IPathfindingService _pathfindingService;
    private readonly LevelData _levelData;
    private readonly RoadConfiguration _roadConfig;

    private bool _isInitialized = false;
    private List<Chair> _chairs = new List<Chair>();
    private List<GameObject> _coins = new List<GameObject>();

    public Game(
        ILevelLoaderService levelService,
        IPassengerService passengerService,
        ICarService carService,
        IPathfindingService pathfindingService,
        LevelData levelData,
        RoadConfiguration roadConfig)
    {
        _levelService = levelService;
        _passengerService = passengerService;
        _carService = carService;
        _pathfindingService = pathfindingService;
        _levelData = levelData;
        _roadConfig = roadConfig;
    }

    public void Initialize()
    {
        Debug.Log("GameManager initialized");
        LoadLevel();
        _ = StartGameplay();
    }

    public void Tick()
    {
        if (!_isInitialized) return;
        // Логика на каждый кадр
    }

    private void LoadLevel()
    {
        _levelService.LoadLevel(_levelData);
        CreateLevelObjects();
        _isInitialized = true;
        Debug.Log($"Level '{_levelData.LevelName}' loaded");
    }

    private void CreateLevelObjects()
    {
        for (int y = 0; y < LevelData.GridHeight; y++)
        {
            for (int x = 0; x < LevelData.GridWidth; x++)
            {
                var cell = _levelService.Grid[x, y];
                CreateCellObject(cell);
            }
        }
    }

    private void CreateCellObject(CellData cell)
    {
        switch (cell.ContentType)
        {
            case CellContentType.Chair:
                CreateChair(cell);
                break;

            case CellContentType.Coin:
                CreateCoin(cell);
                break;
        }
    }

    private void CreateChair(CellData cell)
    {
        // Определяем, статичное ли кресло
        bool isStatic = cell.ChairType == ChairType.Static;

        // Создаем кресло с правильным конструктором
        var chair = new Chair(cell.ChairType, cell.GridPosition, cell.WorldPosition, isStatic);
        cell.ChairObject = chair;
        _chairs.Add(chair);

        // Если в данных клетки указан пассажир
        if (cell.PassengerType != PassengerType.None)
        {
            var passenger = _passengerService.CreatePassenger(
                cell.PassengerType,
                cell.GridPosition,
                cell.WorldPosition + Vector3.up * 0.5f
            );
            chair.AssignPassenger(passenger);
        }
    }

    private void CreateCoin(CellData cell)
    {
        cell.HasCoin = true;
        var coinObject = CreateCoinObject(cell.WorldPosition);
        cell.CoinObject = coinObject;
        _coins.Add(coinObject);
    }

    private GameObject CreateCoinObject(Vector3 position)
    {
        var coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.transform.position = position + Vector3.up * 0.2f;
        coin.transform.localScale = new Vector3(0.3f, 0.05f, 0.3f);
        coin.GetComponent<Renderer>().material.color = Color.yellow;
        return coin;
    }

    private async Task StartGameplay()
    {
        await Task.Delay(1000);
        if (!_isInitialized) return;

        await TestPassengerMovement();
    }

    private async Task TestPassengerMovement()
    {
        var passenger = FindFirstPassenger();
        var car = _carService.GetFirstCar();

        if (passenger != null && car != null)
        {
            bool success = await _passengerService.MovePassengerToCar(passenger, car);
            Debug.Log(success ? "Успех!" : "Не удалось");
        }
    }

    private Passenger FindFirstPassenger()
    {
        foreach (var chair in _chairs)
        {
            if (chair.HasPassenger)
            {
                return chair.Passenger;
            }
        }
        return null;
    }

    public void Cleanup()
    {
        // Очищаем сервисы
        _carService.Cleanup();
        _passengerService.Cleanup();

        // Очищаем объекты уровня
        foreach (var chair in _chairs)
        {
            chair.Dispose();
        }
        _chairs.Clear();

        foreach (var coin in _coins)
        {
            if (coin != null)
            {
                UnityEngine.Object.Destroy(coin);
            }
        }
        _coins.Clear();

        _isInitialized = false;
        Debug.Log("GameManager cleaned up");
    }
}