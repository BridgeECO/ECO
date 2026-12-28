using UnityEngine;

/// <summary>
/// 현재 걸려 있는 추가 속도 보정들을 보관하고 합산한다.
/// 매 프레임 합산되므로 할당이 생기지 않도록 고정 배열에 구조체를 제자리 갱신한다.
/// </summary>
public class PlayerSpeedCorrectionRegistry
{
    private const int MAX_CORRECTION_SOURCES = 4;

    // 액션 30판 〔보정-3b〕: 보정이 실제로 미는 쪽의 반대로 움직이면 추가 속도의 절반만큼만 빼진다.
    private const float REVERSE_CORRECTION_RATIO = 0.5f;

    private PlayerSpeedCorrection[] _corrections = new PlayerSpeedCorrection[MAX_CORRECTION_SOURCES];
    private int _correctionCount;
    private bool _hasLoggedOverflow;

    public int CorrectionCount => _correctionCount;

    // 세로 보정(벨트 옆면)만 걸려 있을 때 공중 가로 보정이 "소스가 아직 붙어 있다"로 읽혀 감쇄를 멈추지 않도록 가로 소스만 센다.
    public int HorizontalCorrectionCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < _correctionCount; i++)
            {
                if (IsHorizontal(_corrections[i].Direction))
                {
                    count++;
                }
            }
            return count;
        }
    }

    // 같은 소스가 여러 콜라이더로 중복 등록해도 항목이 하나만 남도록 덮어쓴다.
    public void SetCorrection(int sourceId, float magnitude, ESpeedCorrectionDirection direction)
    {
        int index = IndexOf(sourceId);
        if (index < 0)
        {
            if (MAX_CORRECTION_SOURCES <= _correctionCount)
            {
                LogOverflowOnce();
                return;
            }

            index = _correctionCount;
            _correctionCount++;
        }

        _corrections[index].SourceId = sourceId;
        _corrections[index].Magnitude = magnitude;
        _corrections[index].Direction = direction;
    }

    public void RemoveCorrection(int sourceId)
    {
        int index = IndexOf(sourceId);
        if (index < 0)
        {
            return;
        }

        // 합산은 순서에 영향을 받지 않으므로 마지막 항목을 당겨와 O(1)로 지운다.
        _correctionCount--;
        _corrections[index] = _corrections[_correctionCount];
    }

    public void ClearCorrections()
    {
        _correctionCount = 0;
        _hasLoggedOverflow = false;
    }

    public float ResolveSum(float horizontalInput)
    {
        float sum = 0f;
        for (int i = 0; i < _correctionCount; i++)
        {
            sum += ResolveValue(_corrections[i], horizontalInput);
        }
        return sum;
    }

    public float ResolveVerticalSum()
    {
        float sum = 0f;
        for (int i = 0; i < _correctionCount; i++)
        {
            sum += ResolveVerticalValue(_corrections[i]);
        }
        return sum;
    }

    // 좌측 보정은 플레이어를 -세기로, 우측 보정은 +세기로 민다.
    // 미는 쪽으로 움직이거나 서 있으면 미는 값을 전부 더하고, 반대쪽으로 움직이면 그 절반만 더한다.
    private float ResolveValue(PlayerSpeedCorrection correction, float horizontalInput)
    {
        switch (correction.Direction)
        {
            case ESpeedCorrectionDirection.Left:
                return ResolvePushValue(-correction.Magnitude, horizontalInput);
            case ESpeedCorrectionDirection.Right:
                return ResolvePushValue(correction.Magnitude, horizontalInput);
            case ESpeedCorrectionDirection.Both:
                // 양방향은 이동 방향 쪽으로 세기를 더한다. Mathf.Sign(0f)이 1f라 가만히 선 플레이어를
                // 밀어버리므로 부호 함수 대신 입력을 그대로 곱한다.
                // PlayerInput.HorizontalInput이 GetAxisRaw라 -1/0/1로 양자화된 덕분에 성립한다.
                return horizontalInput * correction.Magnitude;
            default:
                // 위, 아래는 세로 합(ResolveVerticalSum)에만 들어간다.
                return 0f;
        }
    }

    // 세기가 음수면 미는 쪽도 뒤집히므로, 방향 칸이 아니라 미는 값의 부호로 반대쪽 이동을 가른다.
    private float ResolvePushValue(float pushValue, float horizontalInput)
    {
        if (horizontalInput * pushValue < 0f)
        {
            return pushValue * REVERSE_CORRECTION_RATIO;
        }
        return pushValue;
    }

    private float ResolveVerticalValue(PlayerSpeedCorrection correction)
    {
        switch (correction.Direction)
        {
            case ESpeedCorrectionDirection.Up:
                return correction.Magnitude;
            case ESpeedCorrectionDirection.Down:
                return -correction.Magnitude;
            default:
                return 0f;
        }
    }

    private bool IsHorizontal(ESpeedCorrectionDirection direction)
    {
        return direction == ESpeedCorrectionDirection.Left
            || direction == ESpeedCorrectionDirection.Right
            || direction == ESpeedCorrectionDirection.Both;
    }

    private int IndexOf(int sourceId)
    {
        for (int i = 0; i < _correctionCount; i++)
        {
            if (_corrections[i].SourceId == sourceId)
            {
                return i;
            }
        }
        return -1;
    }

    // 매 물리 스텝 호출될 수 있는 경로라 보간 문자열 할당이 생기지 않도록 한 번만 남긴다.
    private void LogOverflowOnce()
    {
        if (_hasLoggedOverflow)
        {
            return;
        }
        _hasLoggedOverflow = true;
        Debug.LogWarning("[PlayerSpeedCorrectionRegistry] 동시에 걸 수 있는 추가 속도 보정 수를 초과했습니다.");
    }
}
