
using System.Threading;
using UnityEngine;

public class ResumeGuard : MonoBehaviour
{
    private CancellationTokenSource _cts;
    private bool _paused, _done;

    private void Start()
    {
        _cts = CancellationTokenSource.CreateLinkedTokenSource(
            Application.exitCancellationToken);

        _ = BossTimerAsync(_cts.Token);
    }

    private void OnDestroy()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused == _paused || _cts == null)
            return;

        _paused = paused;

        _cts.Cancel();
        _cts.Dispose();

        _cts = CancellationTokenSource.CreateLinkedTokenSource(
            Application.exitCancellationToken);

        if (paused)
        {
            Debug.Log("[ResumeGuard] Timer cancelled");
            return;
        }

        if (!_done)
        {
            Debug.Log("[ResumeGuard] Timer restarted");
            _ = BossTimerAsync(_cts.Token);
        }
    }

    private async Awaitable BossTimerAsync(CancellationToken ct)
    {
        try
        {
            await Awaitable.WaitForSecondsAsync(5f, ct);
            ct.ThrowIfCancellationRequested();

            if (!_done)
                Spawn();
        }
        catch (System.OperationCanceledException)
        {
            // Expected when paused or cancelled.
        }
    }

    private void Spawn()
    {
        _done = true;
        Debug.Log("Boss spawned");
    }
}
