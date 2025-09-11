using DG.Tweening;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class Passenger : System.IDisposable
{
    public PassengerType Type { get; private set; }
    public Vector2Int GridPosition { get; private set; }
    public Vector3 WorldPosition { get; private set; }
    public GameObject VisualObject { get; private set; }
    public bool IsMoving { get; private set; }

    private Tween _moveTween;

    public Passenger(PassengerType type, Vector2Int gridPos, Vector3 worldPos)
    {
        Type = type;
        GridPosition = gridPos;
        WorldPosition = worldPos;
        VisualObject = CreateVisualObject();
        IsMoving = false;
    }

    public void ChangeType(PassengerType newType)
    {
        Type = newType;
        UpdateVisualColor();
    }

    private void UpdateVisualColor()
    {
        if (VisualObject != null)
        {
            var renderer = VisualObject.GetComponent<Renderer>();
            renderer.material.color = GetPassengerColor(Type);
        }
    }

    public async Task MoveAlongPath(List<Vector3> path)
    {
        _moveTween?.Kill();

        IsMoving = true;

        try
        {
            foreach (var point in path)
            {
                await MoveToPoint(point);
                WorldPosition = point;
                GridPosition = CalculateGridPosition(point);
            }
        }
        finally
        {
            IsMoving = false;
        }
    }

    private Task MoveToPoint(Vector3 target)
    {
        var completionSource = new TaskCompletionSource<bool>();

        _moveTween = VisualObject.transform.DOMove(target, 0.3f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() => completionSource.SetResult(true))
            .OnKill(() => completionSource.SetResult(false));

        return completionSource.Task;
    }

    private Vector2Int CalculateGridPosition(Vector3 worldPosition)
    {
        return new Vector2Int(
            Mathf.FloorToInt(worldPosition.x),
            Mathf.FloorToInt(worldPosition.z)
        );
    }

    public void EnterCar(Car car)
    {
        if (VisualObject != null)
        {
            GameObject.Destroy(VisualObject);
            VisualObject = null;
        }
    }

    public void Dispose()
    {
        if (VisualObject != null)
        {
            GameObject.Destroy(VisualObject);
            VisualObject = null;
        }
    }

    private GameObject CreateVisualObject()
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        obj.transform.position = WorldPosition;
        obj.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);

        var renderer = obj.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.color = GetPassengerColor(Type);

        var collider = obj.GetComponent<Collider>();
        if (collider != null) collider.isTrigger = true;

        return obj;
    }

    private Color GetPassengerColor(PassengerType type)
    {
        switch (type)
        {
            case PassengerType.Red: 
                return Color.red;

            case PassengerType.Blue: 
                return Color.blue;

            default: 
                return Color.white;
        }
    }
}