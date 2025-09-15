using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public interface ILevelService
{
    bool IsLevelLoaded { get; }

    void LoadLevel(LevelData levelData);
    void UnloadLevel();

    bool CanInteract();
    void OnChairSelected(Chair chair);
    void OnChairDeselected();
    Task<bool> TryProcessChairMovement(Chair chair, Vector2Int targetPosition);
    Task ProcessAutomaticPassengerMovement();

    Chair GetChairByView(ChairView chairView);
    void RegisterChair(Chair chair, ChairView chairView);

    Car GetFirstCar();
    List<Car> GetAllCars();
}