using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 에너지원이 지금 공급해야 하는지 정한다. 에너지원의 켜짐 상태와 작동 중인 스위치를 기록하고 공급 패턴의 규칙을 적용한다.
/// </summary>
public class EnergySupplyRule
{
    // 기획서는 에너지원 하나에 스위치 하나를 전제한다. 여럿이 물리면 하나라도 작동 중일 때 작동한 것으로 본다.
    private List<Object> _operatingSwitches = new List<Object>();

    // 켜진 채 시작했거나 스위치 밖에서 켠 에너지원은 작동이 끝나도 끄지 않도록, 스위치가 켰을 때만 세운다.
    private bool _isActivatedBySwitch;

    public bool IsDeviceActive { get; private set; }

    public void Reset(bool isActiveOnStart)
    {
        _operatingSwitches.Clear();
        _isActivatedBySwitch = false;
        IsDeviceActive = isActiveOnStart;
    }

    // 꺼진 채 시작한 에너지원은 연결된 스위치가 하나라도 작동하는 동안만 켜져 공급 패턴을 따르고, 작동이 모두 끝나면 꺼진다.
    // Switch 패턴은 공급 여부를 작동 여부로 정하므로 첫 작동 뒤로 켜진 채 둔다. 작동이 끝날 때 끄면 반전 에너지원이 공급할 때가 없어진다.
    // 이번 신호로 켜졌으면 true를 돌려준다.
    public bool SetSwitchSignal(Object sender, bool isOperated, EEnergySupplyPattern pattern)
    {
        bool isRegistered = _operatingSwitches.Contains(sender);
        if (isOperated && !isRegistered)
        {
            _operatingSwitches.Add(sender);
        }
        else if (!isOperated && isRegistered)
        {
            _operatingSwitches.Remove(sender);
        }

        if (!isOperated)
        {
            if (_operatingSwitches.Count == 0 && _isActivatedBySwitch)
            {
                SetDeviceActive(false);
            }
            return false;
        }

        bool isActivated = SetDeviceActive(true);
        if (isActivated && pattern != EEnergySupplyPattern.Switch)
        {
            _isActivatedBySwitch = true;
        }
        return isActivated;
    }

    // 켜짐 상태가 실제로 바뀌었을 때만 true를 돌려준다. 켜짐이 바뀌면 스위치가 켰다는 표시는 더 이상 맞지 않아 지운다.
    public bool SetDeviceActive(bool isActive)
    {
        if (IsDeviceActive == isActive)
        {
            return false;
        }

        IsDeviceActive = isActive;
        _isActivatedBySwitch = false;
        return true;
    }

    public bool Evaluate(EEnergySupplyPattern pattern, bool isInverted, bool isCycleSupplying)
    {
        if (!IsDeviceActive)
        {
            return false;
        }

        switch (pattern)
        {
            case EEnergySupplyPattern.Irregular:
            case EEnergySupplyPattern.Periodic:
                return isCycleSupplying;
            case EEnergySupplyPattern.Switch:
                bool isOperated = 0 < _operatingSwitches.Count;
                return isInverted ? !isOperated : isOperated;
            default:
                return true;
        }
    }
}
