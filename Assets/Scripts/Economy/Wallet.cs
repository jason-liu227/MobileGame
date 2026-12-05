using UnityEngine;

public class Wallet : MonoBehaviour
{
    public static Wallet Instance { get; private set; }

    private const string CoinsKey = "wallet_coins";
    private const string LevelKey = "wallet_level";

    public int Coins { get; private set; }
    public int Level { get; private set; }

    public event System.Action Changed;

    public int NextCost => (int)(100 * Mathf.Pow(1.5f, Level));

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        LoadProgress();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void SaveProgress()
    {
        PlayerPrefs.SetInt(CoinsKey, Coins);
        PlayerPrefs.SetInt(LevelKey, Level);
        PlayerPrefs.Save();

        Debug.Log($"[Wallet] Saved coins={Coins}, level={Level}");
    }

    public void LoadProgress()
    {
        Coins = Mathf.Max(0, PlayerPrefs.GetInt(CoinsKey, 0));
        Level = Mathf.Max(0, PlayerPrefs.GetInt(LevelKey, 0));

        Changed?.Invoke();

        Debug.Log($"[Wallet] Loaded coins={Coins}, level={Level}");
    }

    public void Earn(int n)
    {
        Coins += n;

        SaveProgress();
        Changed?.Invoke();
    }

    public void Restore(int c, int l)
    {
        Coins = Mathf.Max(0, c);
        Level = Mathf.Max(0, l);

        SaveProgress();
        Changed?.Invoke();
    }

    public bool TryUpgrade()
    {
        int cost = NextCost;

        if (Coins < cost)
            return false;

        Coins -= cost;
        Level++;

        Telemetry.Log(
            "upgrade_purchased",
            ("upgrade_id", "speed"),
            ("level", Level),
            ("cost", cost),
            ("coins_left", Coins)
        );

        SaveProgress();
        Changed?.Invoke();

        return true;
    }
}
