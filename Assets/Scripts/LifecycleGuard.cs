using UnityEngine;

public class LifecycleGuard : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    public static event System.Action<bool> PausedChanged;

    void OnApplicationPause(bool paused)
    {
        if (paused)
            SetPaused(true);
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused)
            SetPaused(true);
    }

    public void SetPaused(bool value)
    {
        if (value == IsPaused)
            return;

        if (value)
        {
            Wallet.Instance?.SaveProgress();
            PlayerPrefs.Save();

            Debug.Log("[LifecycleGuard] Progress saved");
        }
        else
        {
            Wallet.Instance?.LoadProgress();

            Debug.Log("[LifecycleGuard] Progress validated");
        }

        IsPaused = value;

        Time.timeScale = value ? 0f : 1f;
        AudioListener.pause = value;

        PausedChanged?.Invoke(value);
    }
}
