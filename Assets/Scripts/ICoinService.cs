using System;
using UnityEngine;

public interface ICoinService
{
    event Action<Vector3, int> OnCoinCollected;
    void RegisterCoin(GameObject coinObject, Vector3 worldPosition);
    void CollectCoin(Vector3 position);
    void Cleanup();
}
