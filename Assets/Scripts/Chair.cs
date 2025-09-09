using UnityEngine;
using System;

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

    public void MoveTo(Vector2Int newGridPos, Vector3 newWorldPos)
    {
        if (IsStatic) 
            return;

        GridPosition = newGridPos;
        WorldPosition = newWorldPos;

        if (VisualObject != null)
            VisualObject.transform.position = newWorldPos;

        if (HasPassenger && Passenger.VisualObject != null)
            Passenger.VisualObject.transform.position = newWorldPos + Vector3.up * 0.5f;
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