using System.Collections.Generic;

public class EnergySegment
{
    public const float NO_LIMIT = float.MaxValue;

    public float HeadDistance { get; set; }
    public float TailDistance { get; set; }
    public bool IsCuttingOff { get; set; }

    // 경로 번호마다 에너지구가 지형에 막힌 에너지원 기준 거리. 막히지 않았으면 NO_LIMIT이다.
    // 한 번 막히면 지형이 비켜도 이 펄스가 끝날 때까지 지우지 않는다(개발 요청서 261126).
    public List<float> PathLimits { get; } = new List<float>();

    // 경로 번호마다 지형 검사를 마친 거리. 다음 프레임에는 여기서부터 머리까지만 훑는다.
    public List<float> CheckedDistances { get; } = new List<float>();

    public void InitPaths(int pathCount, float checkedDistance)
    {
        PathLimits.Clear();
        CheckedDistances.Clear();
        for (int i = 0; i < pathCount; i++)
        {
            PathLimits.Add(NO_LIMIT);
            CheckedDistances.Add(checkedDistance);
        }
    }
}
