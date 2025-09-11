using UnityEngine;
using System;
using DG.Tweening;
using System.Threading.Tasks;

public class Chair : IDisposable
{
    public ChairType Type { get; private set; }
    public Vector2Int GridPosition { get; private set; }
    public Vector3 WorldPosition { get; private set; }
    public GameObject VisualObject { get; private set; }
    public bool IsStatic { get; private set; }
    public Passenger Passenger { get; private set; }
    public bool HasPassenger => Passenger != null;
    public PassengerType PassengerType => HasPassenger ? Passenger.Type : PassengerType.None;

    private Tween _moveTween;

    public Chair(ChairType type, Vector2Int gridPos, Vector3 worldPos, bool isStatic)
    {
        Type = type;
        GridPosition = gridPos;
        WorldPosition = worldPos;
        IsStatic = isStatic;
        VisualObject = CreateVisualObject();
    }

    public void AssignPassenger(Passenger passenger)
    {
        Passenger = passenger;

        if (passenger != null && passenger.VisualObject != null)
            passenger.VisualObject.transform.position = WorldPosition + Vector3.up * 0.5f;
    }

    public void RemovePassenger()
    {
        Passenger = null;
    }

    public Task MoveTo(Vector2Int newGridPos, Vector3 newWorldPos)
    {
        if (IsStatic) 
            return Task.CompletedTask;

        // Останавливаем предыдущую анимацию
        _moveTween?.Kill();

        GridPosition = newGridPos;
        WorldPosition = newWorldPos;

        var completionSource = new TaskCompletionSource<bool>();

        // Анимация движения кресла
        _moveTween = VisualObject.transform.DOMove(newWorldPos, 0.5f)
            .SetEase(Ease.OutBack)
            .OnComplete(() =>
            {
                // Если есть пассажир, двигаем его тоже
                if (HasPassenger)
                {
                    Passenger.VisualObject.transform.DOMove(
                        newWorldPos + Vector3.up * 0.5f,
                        0.5f
                    ).SetEase(Ease.OutBack);
                }
                completionSource.SetResult(true);
            });

        return completionSource.Task;
    }

    public void Dispose()
    {
        if (VisualObject != null)
        {
            UnityEngine.Object.Destroy(VisualObject);
            VisualObject = null;
        }

        Passenger = null;
    }

    private GameObject CreateVisualObject()
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.transform.position = WorldPosition;
        obj.transform.localScale = new Vector3(0.8f, 0.2f, 0.8f);

        var renderer = obj.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = IsStatic ? Color.gray : Color.blue;

        return obj;
    }
}