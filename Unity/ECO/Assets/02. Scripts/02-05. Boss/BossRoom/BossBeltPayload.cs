using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class BossBeltPayload : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D _rigidbody;

    [SerializeField]
    private Collider2D _payloadCollider;

    [SerializeField]
    private float _surfaceOffset = 0.75f;

    [SerializeField]
    private float _fallGravityScale = 1f;

    [SerializeField]
    private float _returnDelay = 4f;

    private EPoolable _poolType;
    private float _endX;
    private float _direction;
    private float _moveSpeed;
    private float _surfaceY;
    private Vector2 _poolReturnPosition;
    private bool _hasPoolReturnPosition;
    private bool _hasFallen;
    private CancellationTokenSource _fallCancellationTokenSource;

    private void OnEnable()
    {
        ResetPayload();
    }

    private void FixedUpdate()
    {
        if (_hasFallen || _poolType == EPoolable.Empty)
        {
            return;
        }

        Vector2 position = _rigidbody.position;
        float nextX = position.x + _direction * _moveSpeed * Time.fixedDeltaTime;
        bool hasReachedEnd = _direction > 0f ? nextX >= _endX : nextX <= _endX;

        if (hasReachedEnd)
        {
            BeginFalling(_endX, position.y);
            return;
        }

        _rigidbody.MovePosition(new Vector2(nextX, _surfaceY + _surfaceOffset));
    }

    private void OnDisable()
    {
        CancelFallReturn();
        ResetPayload();
    }

    public void InitPayload(EPoolable poolType, float beltStartX, float beltEndX, float surfaceY,
        float direction, float moveSpeed)
    {
        _poolType = poolType;
        _surfaceY = surfaceY;
        _direction = direction;
        _moveSpeed = Mathf.Max(0f, moveSpeed);
        Bounds payloadBounds = _payloadCollider.bounds;
        float leftEdgeOffset = payloadBounds.min.x - _rigidbody.position.x;
        float rightEdgeOffset = payloadBounds.max.x - _rigidbody.position.x;
        float startX = direction > 0f
            ? beltStartX - leftEdgeOffset
            : beltEndX - rightEdgeOffset;
        _poolReturnPosition = new Vector2(startX, surfaceY + _surfaceOffset);
        _hasPoolReturnPosition = true;
        _endX = direction > 0f
            ? beltEndX - leftEdgeOffset
            : beltStartX - rightEdgeOffset;
        _rigidbody.position = _poolReturnPosition;
    }

    private void BeginFalling(float endX, float currentY)
    {
        _hasFallen = true;
        _rigidbody.position = new Vector2(endX, currentY);
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        _rigidbody.gravityScale = _fallGravityScale;
        _rigidbody.linearVelocity = new Vector2(_direction * _moveSpeed, 0f);
        _fallCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(
            gameObject.GetCancellationTokenOnDestroy());
        ReturnAfterDelayAsync(_fallCancellationTokenSource.Token).Forget();
    }

    private async UniTask ReturnAfterDelayAsync(CancellationToken cancellationToken)
    {
        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(Mathf.Max(0f, _returnDelay)),
                cancellationToken: cancellationToken);
            PoolManager.Instance.Push(_poolType, gameObject);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private void CancelFallReturn()
    {
        if (_fallCancellationTokenSource == null)
        {
            return;
        }

        _fallCancellationTokenSource.Cancel();
        _fallCancellationTokenSource.Dispose();
        _fallCancellationTokenSource = null;
    }

    private void ResetPayload()
    {
        _poolType = EPoolable.Empty;
        _endX = 0f;
        _direction = 0f;
        _moveSpeed = 0f;
        _surfaceY = 0f;
        _hasFallen = false;

        if (_rigidbody == null)
        {
            return;
        }

        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.angularVelocity = 0f;
        _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        _rigidbody.gravityScale = 0f;
        if (_hasPoolReturnPosition)
        {
            _rigidbody.position = _poolReturnPosition;
        }
    }
}
