using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UpgradePurchaseButton : MonoBehaviour
{
    [SerializeField] private WeaponUpgradeType upgradeType;
    [SerializeField, Min(1)] private int baseCost = 5;
    [SerializeField, Min(1)] private int maxLevel = 5;
    [SerializeField] private TMP_Text statusText;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Purchase);
    }

    private void OnEnable()
    {
        CoinWallet.TotalCoinsChanged += Refresh;
        WeaponUpgradeProgress.UpgradeLevelsChanged += RefreshLevels;
        Refresh(CoinWallet.TotalCoins);
    }

    private void OnDisable()
    {
        CoinWallet.TotalCoinsChanged -= Refresh;
        WeaponUpgradeProgress.UpgradeLevelsChanged -= RefreshLevels;
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(Purchase);
    }

    private void Purchase()
    {
        int level = WeaponUpgradeProgress.GetLevel(upgradeType);
        if (level >= maxLevel) return;

        int price = baseCost * (level + 1);
        if (!CoinWallet.TrySpendCoins(price))
        {
            if (statusText != null)
                statusText.text = "NEED " + (price - CoinWallet.TotalCoins) + " MORE COINS";
            return;
        }

        WeaponUpgradeProgress.AddLevel(upgradeType);
        Refresh(CoinWallet.TotalCoins);
    }

    public int GetSpentCoinTotal()
    {
        int purchasedLevels = WeaponUpgradeProgress.GetLevel(upgradeType);
        return Mathf.Max(0, baseCost) * purchasedLevels * (purchasedLevels + 1) / 2;
    }

    private void Refresh(int totalCoins)
    {
        int level = WeaponUpgradeProgress.GetLevel(upgradeType);
        bool isMaxed = level >= maxLevel;
        if (statusText != null)
        {
            statusText.text = isMaxed
                ? "MAX LEVEL"
                : "LV " + level + "  /  BUY " + (baseCost * (level + 1));
        }

        if (button != null)
            button.interactable = !isMaxed;
    }

    private void RefreshLevels()
    {
        Refresh(CoinWallet.TotalCoins);
    }
}
