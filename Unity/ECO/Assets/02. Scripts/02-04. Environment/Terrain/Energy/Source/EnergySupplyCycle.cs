using UnityEngine;

/// <summary>
/// 규칙, 불규칙 방식 에너지원의 공급과 차단을 구간마다 번갈아 바꾸는 타이머.
/// 편차가 0이면 구간 길이가 고정이고, 0보다 크면 구간마다 평균 ± 편차 안에서 고르게 뽑는다.
/// </summary>
public class EnergySupplyCycle
{
    // 뽑힌 구간이 한 프레임 만에 끝나 깜빡임이 튀지 않게 막는 하한. 규칙 방식 시간 칸의 최소값과 같다.
    private const float MIN_DRAWN_DURATION = 0.1f;

    private float _supplyDuration;
    private float _cutoffDuration;
    private float _durationDeviation;
    private float _remainingDuration;

    public bool IsSupplying { get; private set; }

    public void Init(float supplyDuration, float cutoffDuration, float durationDeviation)
    {
        _supplyDuration = supplyDuration;
        _cutoffDuration = cutoffDuration;
        _durationDeviation = durationDeviation;
        Restart();
    }

    public void Restart()
    {
        IsSupplying = true;
        _remainingDuration = DrawDuration(_supplyDuration);
    }

    // 공급과 차단이 바뀐 프레임에만 true를 돌려준다.
    public bool Tick(float deltaTime)
    {
        _remainingDuration -= deltaTime;
        if (0f < _remainingDuration)
        {
            return false;
        }

        IsSupplying = !IsSupplying;
        _remainingDuration = DrawDuration(IsSupplying ? _supplyDuration : _cutoffDuration);
        return true;
    }

    // 편차가 0이면 무작위를 부르지 않아, 규칙 방식은 예전과 같은 길이로 돈다.
    private float DrawDuration(float averageDuration)
    {
        if (_durationDeviation <= 0f)
        {
            return averageDuration;
        }

        float duration = Random.Range(averageDuration - _durationDeviation, averageDuration + _durationDeviation);
        return Mathf.Max(MIN_DRAWN_DURATION, duration);
    }
}
