using System.Collections.Generic;

/// <summary>
/// 코어에 에너지를 보내는 공급자마다 그 에너지가 덮고 있는 코어 노드 수를 세어, 지금 공급 중인 서로 다른 공급자 수를 낸다.
/// 기획서는 에너지원 기준으로 센다. 같은 에너지원의 에너지가 두 길로 코어를 지나도 1개다.
/// </summary>
public class EnergyCoreSupplyCounter
{
    // 공급자 수가 많지 않고 노드 켜짐이 바뀔 때만 불리므로, 사전 대신 같은 인덱스로 맞춘 목록 두 개를 쓴다.
    private List<object> _suppliers = new List<object>();
    private List<int> _supplyCounts = new List<int>();

    public int SupplierCount => _suppliers.Count;

    public void SetSupplied(object supplier, bool isSupplied)
    {
        int index = IndexOf(supplier);
        if (isSupplied)
        {
            AddSupply(supplier, index);
            return;
        }
        RemoveSupply(index);
    }

    private void AddSupply(object supplier, int index)
    {
        if (index < 0)
        {
            _suppliers.Add(supplier);
            _supplyCounts.Add(1);
            return;
        }
        _supplyCounts[index]++;
    }

    // 넣은 적 없는 공급자를 빼라는 신호는 무시한다. 공급자의 마지막 노드가 빠질 때만 목록에서 지운다.
    private void RemoveSupply(int index)
    {
        if (index < 0)
        {
            return;
        }

        _supplyCounts[index]--;
        if (0 < _supplyCounts[index])
        {
            return;
        }
        _suppliers.RemoveAt(index);
        _supplyCounts.RemoveAt(index);
    }

    // 공급자는 열쇠로만 쓰므로 Unity의 == 대신 참조로 비교한다.
    private int IndexOf(object supplier)
    {
        for (int i = 0; i < _suppliers.Count; i++)
        {
            if (ReferenceEquals(_suppliers[i], supplier))
            {
                return i;
            }
        }
        return -1;
    }
}
