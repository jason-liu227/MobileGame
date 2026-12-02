using System;
using System.IO;
using UnityEngine;

public class StoreShot : MonoBehaviour
{
    [SerializeField] private Canvas hudCanvas;
    [SerializeField] private int superSize = 1;

    private bool capturing;

    public async Awaitable CaptureAsync(string tag)
    {
        if (capturing)
            return;

        capturing = true;
        bool hudWasEnabled = hudCanvas != null && hudCanvas.enabled;
        var cancellation = destroyCancellationToken;
        Texture2D screenshot = null;
        try
        {
            if (hudWasEnabled)
                hudCanvas.enabled = false;

            await Awaitable.EndOfFrameAsync(cancellation);
            screenshot = ScreenCapture.CaptureScreenshotAsTexture(Mathf.Max(1, superSize));
            string file = $"{tag}_{screenshot.width}x{screenshot.height}.png";
            string path = Path.Combine(Application.persistentDataPath, file);
            File.WriteAllBytes(path, screenshot.EncodeToPNG());
            Debug.Log($"Saved screenshot to {path}", this);
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, this);
        }
        finally
        {
            if (screenshot != null)
                Destroy(screenshot);
            if (hudWasEnabled && hudCanvas != null)
                hudCanvas.enabled = true;
            capturing = false;
        }
    }
}
