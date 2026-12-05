
using System;
using System.Threading;
using UnityEngine;

public class FakePurchaseProvider : IPurchaseProvider
{
    public async Awaitable<bool> PurchaseAsync(string productId)
    {
        if (LifecycleGuard.IsPaused)
            return false;

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(
            Application.exitCancellationToken);

        void HandlePause(bool paused)
        {
            if (paused)
                cts.Cancel();
        }

        LifecycleGuard.PausedChanged += HandlePause;

        try
        {
            Debug.Log("[iap-stub] purchase " + productId);

            await Awaitable.WaitForSecondsAsync(0.5f, cts.Token);

            cts.Token.ThrowIfCancellationRequested();

            return true;
        }
        catch (OperationCanceledException)
        {
            Debug.Log("[iap-stub] Purchase cancelled");
            return false;
        }
        finally
        {
            LifecycleGuard.PausedChanged -= HandlePause;
        }
    }
}
