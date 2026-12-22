using System;
using UnityEngine;

public static class CoinWallet
{
    private const string TotalCoinsKey = "Contra.TotalCoins";
    private static int totalCoins = -1;
    private static int mapCoins;

    public static event Action<int> TotalCoinsChanged;
    public static event Action<int> MapCoinsChanged;

    public static int TotalCoins
    {
        get
        {
            EnsureLoaded();
            return totalCoins;
        }
    }

    public static int MapCoins => mapCoins;

    public static void BeginMap()
    {
        mapCoins = 0;
        MapCoinsChanged?.Invoke(mapCoins);
    }

    public static void AddCoin()
    {
        EnsureLoaded();
        mapCoins++;
        totalCoins++;
        SaveTotal();
        MapCoinsChanged?.Invoke(mapCoins);
        TotalCoinsChanged?.Invoke(totalCoins);
    }

    public static void AddCoins(int amount)
    {
        if (amount <= 0) return;

        EnsureLoaded();
        totalCoins += amount;
        SaveTotal();
        TotalCoinsChanged?.Invoke(totalCoins);
    }

    public static bool TrySpendCoins(int amount)
    {
        EnsureLoaded();
        if (amount < 0 || totalCoins < amount)
            return false;

        totalCoins -= amount;
        SaveTotal();
        TotalCoinsChanged?.Invoke(totalCoins);
        return true;
    }

    private static void EnsureLoaded()
    {
        if (totalCoins >= 0) return;
        totalCoins = Mathf.Max(0, PlayerPrefs.GetInt(TotalCoinsKey, 0));
    }

    private static void SaveTotal()
    {
        PlayerPrefs.SetInt(TotalCoinsKey, totalCoins);
        PlayerPrefs.Save();
    }
}

public enum WeaponUpgradeType
{
    Firepower,
    FireRate,
    Vitality
}

public static class WeaponUpgradeProgress
{
    public static event Action UpgradeLevelsChanged;

    public static int GetLevel(WeaponUpgradeType type)
    {
        return Mathf.Max(0, PlayerPrefs.GetInt("Contra.Upgrade." + type, 0));
    }

    public static void AddLevel(WeaponUpgradeType type)
    {
        PlayerPrefs.SetInt("Contra.Upgrade." + type, GetLevel(type) + 1);
        PlayerPrefs.Save();
        UpgradeLevelsChanged?.Invoke();
    }

    public static void ResetAll()
    {
        PlayerPrefs.DeleteKey("Contra.Upgrade." + WeaponUpgradeType.Firepower);
        PlayerPrefs.DeleteKey("Contra.Upgrade." + WeaponUpgradeType.FireRate);
        PlayerPrefs.DeleteKey("Contra.Upgrade." + WeaponUpgradeType.Vitality);
        PlayerPrefs.Save();
        UpgradeLevelsChanged?.Invoke();
    }

    public static int BulletDamage => 1 + GetLevel(WeaponUpgradeType.Firepower);

    public static float ApplyFireRate(float baseCooldown)
    {
        float upgradedCooldown = baseCooldown * Mathf.Pow(0.85f, GetLevel(WeaponUpgradeType.FireRate));
        return Mathf.Max(0.07f, upgradedCooldown);
    }

    public static int ExtraLives => GetLevel(WeaponUpgradeType.Vitality);
}
