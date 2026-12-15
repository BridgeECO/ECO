using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;

public sealed class BossStateWaiter
{
    private readonly Dictionary<EBossState, List<UniTaskCompletionSource>> _waiters = new();

    public async UniTask WaitAsync(EBossState currentState, EBossState targetState,
        CancellationToken cancellationToken, CancellationToken destroyToken)
    {
        using CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken, destroyToken);
        linkedCts.Token.ThrowIfCancellationRequested();

        if (currentState == targetState)
        {
            return;
        }

        if (!_waiters.TryGetValue(targetState, out List<UniTaskCompletionSource> waiters))
        {
            waiters = new List<UniTaskCompletionSource>();
            _waiters.Add(targetState, waiters);
        }

        UniTaskCompletionSource completion = new UniTaskCompletionSource();
        waiters.Add(completion);

        try
        {
            await completion.Task.AttachExternalCancellation(linkedCts.Token);
        }
        finally
        {
            RemoveWaiter(targetState, waiters, completion);
        }
    }

    public void NotifyStateEntered(EBossState state)
    {
        if (!_waiters.TryGetValue(state, out List<UniTaskCompletionSource> waiters))
        {
            return;
        }

        // 완료된 대기의 후속 작업이 새 상태 대기를 등록할 수 있으므로 먼저 분리한다.
        _waiters.Remove(state);
        for (int i = 0; i < waiters.Count; i++)
        {
            waiters[i].TrySetResult();
        }
    }

    private void RemoveWaiter(EBossState state, List<UniTaskCompletionSource> waiters,
        UniTaskCompletionSource completion)
    {
        if (!_waiters.TryGetValue(state, out List<UniTaskCompletionSource> currentWaiters) ||
            !ReferenceEquals(currentWaiters, waiters))
        {
            return;
        }

        waiters.Remove(completion);
        if (waiters.Count == 0)
        {
            _waiters.Remove(state);
        }
    }
}
