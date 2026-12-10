using UnityEngine;

public static class BossBeltPayloadPoolPrewarmer
{
    public static bool Prewarm(EPoolable poolType, int count, Bounds beltBounds,
        float direction, float moveSpeed, Object context)
    {
        GameObject[] pooledObjects = new GameObject[count];
        int createdCount = 0;
        bool allObjectsValid = true;

        for (int i = 0; i < count; i++)
        {
            GameObject pooledObject = PoolManager.Instance.Pop(poolType);
            if (pooledObject == null)
            {
                allObjectsValid = false;
                break;
            }

            pooledObjects[createdCount] = pooledObject;
            createdCount++;
            BossBeltPayload payload = pooledObject.GetComponent<BossBeltPayload>();
            if (payload == null)
            {
                Debug.LogError($"{pooledObject.name} 프리팹에 BossBeltPayload가 없습니다.", pooledObject);
                allObjectsValid = false;
                break;
            }

            payload.InitPayload(poolType, beltBounds.min.x, beltBounds.max.x,
                beltBounds.max.y, direction, moveSpeed);
        }

        for (int i = 0; i < createdCount; i++)
        {
            PoolManager.Instance.Push(poolType, pooledObjects[i]);
        }

        return allObjectsValid && createdCount == count;
    }
}
