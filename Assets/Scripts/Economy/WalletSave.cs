using UnityEngine;

public static class WalletSave
{
    public static void Save(Wallet wallet)
    {
        if (wallet != null)
            wallet.SaveProgress();
    }

    public static void Load(Wallet wallet)
    {
        if (wallet != null)
            wallet.LoadProgress();
    }
}
