using System.Threading.Tasks;
using UnityEngine;

public class Chair : System.IDisposable
{
    public ChairType Type { get; private set; }
    public Vector2Int GridPosition { get; private set; }
    public Vector3 WorldPosition { get; private set; }
    public bool IsStatic { get; private set; }
    public Passenger Passenger { get; private set; }
    public bool HasPassenger => Passenger != null;

    public ChairView View { get; set; }

    public Chair(ChairType type, Vector2Int gridPos, Vector3 worldPos, bool isStatic)
    {
        Type = type;
        GridPosition = gridPos;
        WorldPosition = worldPos;
        IsStatic = isStatic;
    }

    public bool CanAcceptPassenger()
    {
        return !HasPassenger;
    }

    public void AssignPassenger(Passenger passenger)
    {
        if (CanAcceptPassenger() == false)
            return;

        Passenger = passenger;
        View?.PlacePassenger(passenger.View);
    }

    public Passenger RemovePassenger()
    {
        var passenger = Passenger;
        Passenger = null;
        View?.RemovePassenger();
        return passenger;
    }

    public async Task MoveTo(Vector2Int newGridPos, Vector3 newWorldPos)
    {
        if (IsStatic)
            return;

        GridPosition = newGridPos;
        WorldPosition = newWorldPos;

        await View.MoveTo(newWorldPos);
    }

    public void Dispose()
    {
        View?.Dispose();
        Passenger = null;
    }
}
