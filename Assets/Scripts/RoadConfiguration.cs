using UnityEngine;

[System.Serializable]
public class RoadConfiguration
{
    public Vector3 StartPosition = new Vector3(5f, 0f, 0f);
    public Vector3 Direction = Vector3.right;
    public float CarSpacing = 2.5f;
    public int MaxCarsInQueue = 3;

    public Vector3 GetQueuePosition(int index)
    {
        return StartPosition + new Vector3(0, 0, -index * CarSpacing);
    }

    public Vector3 GetExitPosition()
    {
        return StartPosition + new Vector3(10f, 0f, 0f);
    }
}