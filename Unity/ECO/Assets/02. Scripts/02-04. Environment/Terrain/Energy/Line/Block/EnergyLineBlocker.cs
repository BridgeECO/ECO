using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 펄스의 머리가 이번 프레임에 지난 구간을 경로마다 훑어, 선보다 앞에 그려지는 지형에 닿으면 그 경로를 막는다.
/// 점이 아니라 지난 검사 지점부터 선분으로 훑으므로, 한 프레임에 많이 나아가도 얇은 지형을 건너뛰지 않는다.
/// </summary>
public class EnergyLineBlocker
{
    private Renderer _referenceRenderer;

    // 컨베이어 같은 기믹 트리거를 지형 몸체로 보지 않도록 트리거 콜라이더는 뺀다.
    private ContactFilter2D _filter;

    // 매 프레임 훑으므로 결과 목록을 재사용한다.
    private List<RaycastHit2D> _hits = new List<RaycastHit2D>();

    // 같은 콜라이더를 여러 프레임 지나므로, 지형인지와 그 렌더러는 처음 만났을 때 한 번만 찾는다. 지형이 아니면 null을 둔다.
    private Dictionary<Collider2D, Renderer> _terrainRenderers = new Dictionary<Collider2D, Renderer>();

    public void Init(Renderer referenceRenderer)
    {
        _referenceRenderer = referenceRenderer;
        _filter = new ContactFilter2D();
        _filter.useTriggers = false;
    }

    public void Refresh(IReadOnlyList<EnergySegment> segments, IReadOnlyList<EnergyLineBranchPath> paths)
    {
        for (int s = 0; s < segments.Count; s++)
        {
            for (int p = 0; p < paths.Count; p++)
            {
                RefreshPath(segments[s], paths, p);
            }
        }
    }

    private void RefreshPath(EnergySegment segment, IReadOnlyList<EnergyLineBranchPath> paths, int pathIndex)
    {
        if (segment.PathLimits[pathIndex] < EnergySegment.NO_LIMIT)
        {
            return;
        }

        EnergyLineBranchPath path = paths[pathIndex];
        float head = EnergySegmentReach.GetHeadOnPath(segment, paths, pathIndex);
        float from = Mathf.Max(segment.CheckedDistances[pathIndex], path.StartDistance);
        if (head <= from)
        {
            return;
        }

        if (TryFindBlock(path, from - path.StartDistance, head - path.StartDistance, out float blockedLocal))
        {
            segment.PathLimits[pathIndex] = path.StartDistance + blockedLocal;
        }
        segment.CheckedDistances[pathIndex] = head;
    }

    // 곡선은 꺾인 선이라, 검사 구간이 꼭짓점을 넘으면 조각마다 따로 훑어야 곡선을 벗어나지 않는다.
    private bool TryFindBlock(EnergyLineBranchPath path, float fromLocal, float toLocal, out float blockedLocal)
    {
        IReadOnlyList<Vector3> waypoints = path.Waypoints;
        IReadOnlyList<float> distances = path.CumulativeDistances;

        for (int i = 0; i < waypoints.Count - 1; i++)
        {
            float pieceStart = Mathf.Max(fromLocal, distances[i]);
            float pieceEnd = Mathf.Min(toLocal, distances[i + 1]);
            if (pieceEnd <= pieceStart)
            {
                continue;
            }

            float length = distances[i + 1] - distances[i];
            Vector3 start = Vector3.Lerp(waypoints[i], waypoints[i + 1], (pieceStart - distances[i]) / length);
            Vector3 end = Vector3.Lerp(waypoints[i], waypoints[i + 1], (pieceEnd - distances[i]) / length);
            if (TryCastPiece(start, end, out float fraction))
            {
                blockedLocal = pieceStart + (pieceEnd - pieceStart) * fraction;
                return true;
            }
        }

        blockedLocal = 0f;
        return false;
    }

    private bool TryCastPiece(Vector3 start, Vector3 end, out float fraction)
    {
        int count = Physics2D.Linecast(start, end, _filter, _hits);
        fraction = 1f;
        bool isFound = false;

        for (int i = 0; i < count; i++)
        {
            RaycastHit2D hit = _hits[i];
            if (isFound && fraction <= hit.fraction)
            {
                continue;
            }

            float lineZ = Mathf.Lerp(start.z, end.z, hit.fraction);
            if (!IsBlockingTerrain(hit.collider, lineZ))
            {
                continue;
            }

            fraction = hit.fraction;
            isFound = true;
        }

        return isFound;
    }

    private bool IsBlockingTerrain(Collider2D collider, float lineZ)
    {
        Renderer terrainRenderer = GetTerrainRenderer(collider);
        return terrainRenderer != null && EnergyBlockSortingComparer.IsInFront(terrainRenderer, _referenceRenderer, lineZ);
    }

    private Renderer GetTerrainRenderer(Collider2D collider)
    {
        if (_terrainRenderers.TryGetValue(collider, out Renderer terrainRenderer))
        {
            return terrainRenderer;
        }

        terrainRenderer = FindTerrainRenderer(collider);
        _terrainRenderers.Add(collider, terrainRenderer);
        return terrainRenderer;
    }

    private Renderer FindTerrainRenderer(Collider2D collider)
    {
        TerrainObject terrain = collider.GetComponentInParent<TerrainObject>();
        if (terrain == null)
        {
            return null;
        }

        if (terrain.TryGetComponent(out Renderer terrainRenderer))
        {
            return terrainRenderer;
        }
        return terrain.GetComponentInChildren<Renderer>();
    }
}
