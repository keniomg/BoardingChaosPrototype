using System;
using UnityEngine;

[Serializable]
public class CellData
{
    public const float CellSize = 0.95f;
    public const float CellHeight = 0.15f;

    public Vector2Int GridPosition;
    public Vector3 WorldPosition;

    public CellContentType ContentType;

    public ChairType ChairType;
    public Chair ChairObject;
    public PassengerType PassengerType;

    public bool HasCoin;
    public GameObject CoinObject;

    [NonSerialized] public GameObject VisualInstance;
}
