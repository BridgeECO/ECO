using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VInspector;

public class BossBeltPayloadSpawner : MonoBehaviour
{
    [Foldout("Hierarchy")]
    [SerializeField]
    private TerrainObject _conveyorTerrainObject;

    [SerializeField]
    private Collider2D _beltCollider;

    [Foldout("Project")]
    [Header("Spawn")]
    [SerializeField]
    private EBossBeltPayloadType _payloadType;

    [SerializeField]
    private bool _isSpawningEnabled;

    [SerializeField]
    private float _spawnInterval = 3f;

    [SerializeField]
    private int _prewarmCount = 3;

    private CancellationTokenSource _spawnCancellationTokenSource;
    private bool _hasPrewarmed;
    private bool _isMovingRight;
    private float _moveSpeed;

    private void OnEnable()
    {
        if (_isSpawningEnabled)
        {
            BeginSpawning();
        }
    }

    private void OnDisable()
    {
        StopSpawning();
    }

    public void SetSpawningEnabled(bool isEnabled)
    {
        _isSpawningEnabled = isEnabled;
        if (!isActiveAndEnabled)
        {
            return;
        }

        if (isEnabled)
        {
            BeginSpawning();
        }
        else
        {
            StopSpawning();
        }
    }

    private void BeginSpawning()
    {
        if (_spawnCancellationTokenSource != null)
        {
            return;
        }

        if (_beltCollider == null)
        {
            Debug.LogError("BossBeltPayloadSpawner에 벨트 콜라이더가 할당되지 않았습니다.", this);
            _isSpawningEnabled = false;
            return;
        }

        if (!BossBeltConveyorSettings.TryRead(_conveyorTerrainObject, this,
                out _isMovingRight, out _moveSpeed))
        {
            _isSpawningEnabled = false;
            return;
        }

        _spawnCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(gameObject.GetCancellationTokenOnDestroy());
        if (!PrewarmPool())
        {
            StopSpawning();
            _isSpawningEnabled = false;
            return;
        }

        SpawnLoopAsync(_spawnCancellationTokenSource.Token).Forget();
    }

    private void StopSpawning()
    {
        if (_spawnCancellationTokenSource == null)
        {
            return;
        }

        _spawnCancellationTokenSource.Cancel();
        _spawnCancellationTokenSource.Dispose();
        _spawnCancellationTokenSource = null;
    }

    private async UniTask SpawnLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(Mathf.Max(0.1f, _spawnInterval)), cancellationToken: cancellationToken);
                SpawnPayload();
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    private bool PrewarmPool()
    {
        if (_hasPrewarmed)
        {
            return true;
        }

        _hasPrewarmed = BossBeltPayloadPoolPrewarmer.Prewarm(GetPoolType(),
            Mathf.Max(1, _prewarmCount), _beltCollider.bounds,
            _isMovingRight ? 1f : -1f, _moveSpeed, this);
        return _hasPrewarmed;
    }

    private void SpawnPayload()
    {
        EPoolable poolType = GetPoolType();
        GameObject payloadObject = PoolManager.Instance.Pop(poolType);
        if (payloadObject == null)
        {
            SetSpawningEnabled(false);
            return;
        }

        BossBeltPayload payload = payloadObject.GetComponent<BossBeltPayload>();
        if (payload == null)
        {
            PoolManager.Instance.Push(poolType, payloadObject);
            Debug.LogError($"{payloadObject.name} 프리팹에 BossBeltPayload가 없습니다.", payloadObject);
            SetSpawningEnabled(false);
            return;
        }

        Bounds beltBounds = _beltCollider.bounds;
        float direction = _isMovingRight ? 1f : -1f;
        InitPayload(payload, poolType, beltBounds, direction);
    }

    private void InitPayload(BossBeltPayload payload, EPoolable poolType, Bounds beltBounds,
        float direction)
    {
        payload.InitPayload(poolType, beltBounds.min.x, beltBounds.max.x, beltBounds.max.y,
            direction, _moveSpeed);
    }

    private EPoolable GetPoolType()
    {
        return _payloadType == EBossBeltPayloadType.SpikeObstacle
            ? EPoolable.BossBeltSpikeObstacle
            : EPoolable.BossBeltFlatContainer;
    }
}
