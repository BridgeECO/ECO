using System.Collections.Generic;
using UnityEngine;

public static class BossBeltConveyorSettings
{
    public static bool TryRead(TerrainObject terrainObject, Object context,
        out bool isMovingRight, out float moveSpeed)
    {
        isMovingRight = false;
        moveSpeed = 0f;
        if (terrainObject == null)
        {
            Debug.LogError("BossBeltPayloadSpawner에 컨베이어 TerrainObject가 할당되지 않았습니다.", context);
            return false;
        }

        IReadOnlyList<TerrainGimmickEntry> entries = terrainObject.GimmickEntries;
        for (int i = 0; i < entries.Count; i++)
        {
            ConveyorBeltGimmickSO conveyorData = entries[i].GimmickData as ConveyorBeltGimmickSO;
            if (conveyorData == null)
            {
                continue;
            }

            float conveyorSpeed = entries[i].BeltSpeed;
            bool isClockwise = conveyorData.Direction == EConveyorBeltDirection.Clockwise;
            isMovingRight = isClockwise == (conveyorSpeed >= 0f);
            moveSpeed = Mathf.Abs(conveyorSpeed);
            if (moveSpeed > 0f)
            {
                return true;
            }

            Debug.LogError("연결된 컨베이어 벨트의 속도가 0입니다.", context);
            return false;
        }

        Debug.LogError("연결된 TerrainObject에 ConveyorBeltGimmickSO가 없습니다.", context);
        return false;
    }
}
