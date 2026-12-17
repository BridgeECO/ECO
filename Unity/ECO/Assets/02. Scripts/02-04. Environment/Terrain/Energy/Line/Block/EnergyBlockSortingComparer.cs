using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// 지형이 에너지 선보다 화면에서 앞에 그려지는지 판단한다.
/// Unity 2D가 그리는 순서와 같게 정렬 레이어, 레이어 안 순서, 카메라 거리(Z) 차례로 비교하고,
/// 앞 단계에서 갈리면 뒤 단계는 보지 않는다. 셋이 모두 같으면 그리는 순서가 정해지지 않으므로 앞으로 보지 않는다.
/// </summary>
public static class EnergyBlockSortingComparer
{
    public static bool IsInFront(Renderer target, Renderer reference, float referenceZ)
    {
        GetSorting(target, out int targetLayer, out int targetOrder);
        GetSorting(reference, out int referenceLayer, out int referenceOrder);

        if (targetLayer != referenceLayer)
        {
            return referenceLayer < targetLayer;
        }

        if (targetOrder != referenceOrder)
        {
            return referenceOrder < targetOrder;
        }

        // 기본 투명 정렬(TransparencySortMode.Default)의 직교 카메라는 -Z 쪽에 있어 Z가 작을수록 앞에 그린다.
        return target.transform.position.z < referenceZ;
    }

    // SortingGroup 안의 렌더러는 가장 바깥 그룹의 값으로 다른 렌더러와 순서를 다툰다.
    private static void GetSorting(Renderer renderer, out int layerValue, out int order)
    {
        int layerID = renderer.sortingLayerID;
        order = renderer.sortingOrder;

        for (Transform current = renderer.transform; current != null; current = current.parent)
        {
            if (current.TryGetComponent(out SortingGroup group))
            {
                layerID = group.sortingLayerID;
                order = group.sortingOrder;
            }
        }

        layerValue = SortingLayer.GetLayerValueFromID(layerID);
    }
}
