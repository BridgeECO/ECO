using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 펄스의 머리는 모든 분기에서 같은 거리로 나아가지만, 지형에 막힌 경로는 그 자리에서 멈춘다.
/// 표시, 코어, 카메라, 소리, 계기판이 같은 기준으로 "에너지가 실제로 닿은 곳"을 읽도록 여기서만 계산한다.
/// </summary>
public static class EnergySegmentReach
{
    // 경로 위에서 에너지가 실제로 닿은 에너지원 기준 거리. 경로에 들어오지 못했으면 경로 시작 거리다.
    public static float GetHeadOnPath(EnergySegment segment, IReadOnlyList<EnergyLineBranchPath> paths, int pathIndex)
    {
        EnergyLineBranchPath path = paths[pathIndex];
        if (IsBlockedBeforeFork(segment, paths, pathIndex))
        {
            return path.StartDistance;
        }

        float head = Mathf.Min(segment.HeadDistance, segment.PathLimits[pathIndex]);
        return Mathf.Clamp(head, path.StartDistance, path.EndDistance);
    }

    // 머리가 이 경로 위를 막힘 없이 지나는 중일 때만 에너지구가 있다.
    public static bool IsOrbAlive(EnergySegment segment, IReadOnlyList<EnergyLineBranchPath> paths, int pathIndex)
    {
        EnergyLineBranchPath path = paths[pathIndex];
        float head = segment.HeadDistance;
        if (head <= path.StartDistance || path.EndDistance <= head)
        {
            return false;
        }

        return GetHeadOnPath(segment, paths, pathIndex) == head;
    }

    // 모든 경로에서 머리가 끝에 닿았거나 막혀, 더 나아갈 에너지구가 남지 않았는지.
    public static bool IsSettled(EnergySegment segment, IReadOnlyList<EnergyLineBranchPath> paths)
    {
        for (int i = 0; i < paths.Count; i++)
        {
            float head = GetHeadOnPath(segment, paths, i);
            if (head == segment.HeadDistance && head < paths[i].EndDistance)
            {
                return false;
            }
        }
        return true;
    }

    // 계기판 막대처럼 선 전체를 한 줄로 보여 줄 때 쓰는, 에너지가 가장 멀리 닿은 거리.
    public static float GetReach(EnergySegment segment, IReadOnlyList<EnergyLineBranchPath> paths)
    {
        float reach = 0f;
        for (int i = 0; i < paths.Count; i++)
        {
            reach = Mathf.Max(reach, GetHeadOnPath(segment, paths, i));
        }
        return reach;
    }

    // 조상 경로가 이 경로의 갈림점에 닿기 전에 막혔으면 이 경로에는 에너지가 들어오지 않는다.
    private static bool IsBlockedBeforeFork(EnergySegment segment, IReadOnlyList<EnergyLineBranchPath> paths, int pathIndex)
    {
        int child = pathIndex;
        int parent = paths[child].ParentIndex;
        while (0 <= parent)
        {
            if (segment.PathLimits[parent] <= paths[child].StartDistance)
            {
                return true;
            }

            child = parent;
            parent = paths[child].ParentIndex;
        }
        return false;
    }
}
