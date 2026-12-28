using System.Collections.Generic;

/// <summary>
/// 선 위의 코어를 에너지가 흐르는 구간에 맞춰 켜고 끈다.
/// </summary>
public class EnergyNodeActivator
{
    private List<EnergyPathNode> _receiverNodes = new List<EnergyPathNode>();

    // 지형에 막힌 경로는 다른 경로보다 덜 나아가므로, 코어마다 놓인 경로의 머리로 판정한다.
    private List<int> _receiverPathIndices = new List<int>();
    private IReadOnlyList<EnergyLineBranchPath> _paths;

    // 코어가 공급자를 구분하는 열쇠로만 쓰고 멤버에 접근하지 않는다.
    // 에너지원 없이 코드로 켜는 선(보스 컷신 등)은 선 자신이 공급자다.
    private object _defaultSupplier;
    private object _supplySource;

    private object Supplier => ReferenceEquals(_supplySource, null) ? _defaultSupplier : _supplySource;

    // 에너지원의 Awake가 먼저 돌아 받아 둔 에너지원은 지우지 않는다.
    public void Init(IReadOnlyList<EnergyLineBranchPath> paths, object defaultSupplier)
    {
        _receiverNodes.Clear();
        _receiverPathIndices.Clear();
        _paths = paths;
        _defaultSupplier = defaultSupplier;

        for (int i = 0; i < paths.Count; i++)
        {
            IReadOnlyList<EnergyPathNode> nodes = paths[i].Nodes;
            for (int j = 0; j < nodes.Count; j++)
            {
                if (nodes[j].EnergyReceiver != null)
                {
                    _receiverNodes.Add(nodes[j]);
                    _receiverPathIndices.Add(i);
                }
            }
        }
    }

    public void SetSupplySource(object supplySource)
    {
        _supplySource = supplySource;
    }

    public void Refresh(IReadOnlyList<EnergySegment> segments)
    {
        for (int i = 0; i < _receiverNodes.Count; i++)
        {
            EnergyPathNode node = _receiverNodes[i];
            bool isActive = IsAnySegmentActive(node, _receiverPathIndices[i], segments);
            if (node.IsActiveInternal == isActive)
            {
                continue;
            }

            node.IsActiveInternal = isActive;
            node.EnergyCore.SetEnergySupplied(Supplier, isActive);
        }
    }

    public void DeactivateAll()
    {
        for (int i = 0; i < _receiverNodes.Count; i++)
        {
            EnergyPathNode node = _receiverNodes[i];
            if (!node.IsActiveInternal)
            {
                continue;
            }

            node.IsActiveInternal = false;
            node.EnergyCore.SetEnergySupplied(Supplier, false);
        }
    }

    // 머리가 코어 중심에 닿으면 켜지고, 꼬리가 출구를 지나 에너지가 완전히 빠져나가면 꺼진다.
    // 매 프레임 호출되므로 인터페이스 열거자가 박싱되지 않게 인덱스로 순회한다.
    private bool IsAnySegmentActive(EnergyPathNode node, int pathIndex, IReadOnlyList<EnergySegment> segments)
    {
        for (int i = 0; i < segments.Count; i++)
        {
            EnergySegment segment = segments[i];
            if (node.ActivationCenterDistance <= EnergySegmentReach.GetHeadOnPath(segment, _paths, pathIndex) &&
                segment.TailDistance < node.DeactivationEndDistance)
            {
                return true;
            }
        }
        return false;
    }
}
