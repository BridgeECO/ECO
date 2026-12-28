using UnityEngine;

// 플레이어 HP 수치 연산만 담당하는 순수 C# 클래스.
// Unity 생명주기와 씬 오브젝트에 의존하지 않으므로 MonoBehaviour가 아닌 POCO 싱글턴으로 관리한다.
// HP 변화 통지는 EventManager 브로드캐스트를 유지한다. (보스 시스템이 PlayerDied를 구독)
public class LifeManager : POCOSingleton<LifeManager>
{
    private const int INITIAL_MAX_HP = 100;

    private int _currentHP = INITIAL_MAX_HP;

    public int CurrentHP
    {
        get => _currentHP;
        private set
        {
            int clampedValue = Mathf.Clamp(value, 0, MaxHP);
            if (_currentHP == clampedValue)
            {
                return;
            }
            _currentHP = clampedValue;
            EventManager.Instance.BroadcastEvent(EEventType.LifeChanged);
            if (_currentHP <= 0)
            {
                EventManager.Instance.BroadcastEvent(EEventType.PlayerDied);
            }
        }
    }

    // 기획상 HP 총량은 플레이에 따라 커지거나 작아질 수 있어 상수로 묶지 않는다.
    // 자르기, 회복, 부활과 세이브 포인트의 채우기가 모두 이 값을 기준으로 한다.
    public int MaxHP { get; private set; } = INITIAL_MAX_HP;

    public void SetLifeOnRespawn()
    {
        CurrentHP = MaxHP;
    }

    /// <summary>
    /// 세이브 포인트 통과와 플레이 세션 시작 시 HP를 총량(최대치)으로 되돌린다.
    /// 인스턴스가 플레이 세션 내내 유지되므로,
    /// 타이틀로 나갔다 새 게임을 시작하는 경로에서도 반드시 호출해야 한다.
    /// </summary>
    public void SetLifeToMax()
    {
        CurrentHP = MaxHP;
    }

    public void TakeDamage(int damage)
    {
        CurrentHP -= damage;
    }

    public void InstantKill()
    {
        CurrentHP = 0;
    }

    public void Recover(int amount)
    {
        if (MaxHP <= CurrentHP)
        {
            return;
        }
        CurrentHP += amount;
    }

    // 도메인 리로드 비활성화 환경에서 플레이 세션 간 상태 잔류 방지
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void InitStaticState()
    {
        ResetInstance();
    }
}
