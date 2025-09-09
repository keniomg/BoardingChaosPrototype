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

    public Passenger(PassengerType type, Vector2Int gridPos, Vector3 worldPos)
    {
        Type = type;
        GridPosition = gridPos;
        WorldPosition = worldPos;
        VisualObject = CreateVisualObject();
        IsMoving = false;
    }

    public async Task MoveAlongPath(List<Vector3> path)
    {
        if (path == null || path.Count == 0)
            return;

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

    private async Task MoveToPoint(Vector3 target)
    {
        float duration = 0.3f;
        float elapsed = 0f;
        Vector3 startPos = VisualObject.transform.position;

        while (elapsed < duration)
        {
            if (VisualObject == null) break;

            VisualObject.transform.position = Vector3.Lerp(startPos, target, elapsed / duration);
            elapsed += Time.deltaTime;
            await Task.Yield();
        }

        if (VisualObject != null)
        {
            VisualObject.transform.position = target;
        }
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