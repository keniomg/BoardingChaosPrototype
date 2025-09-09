using UnityEngine;
using System.Collections.Generic;

public interface IPathfindingService
{
    List<Vector3> FindPath(Vector3 startWorldPos, Vector3 targetWorldPos);
}
