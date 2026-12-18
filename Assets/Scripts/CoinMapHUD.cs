using TMPro;
using UnityEngine;

public class CoinMapHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text coinCountText;

    private void Awake()
    {
        CoinWallet.BeginMap();
    }

    private void OnEnable()
    {
        CoinWallet.MapCoinsChanged += UpdateCount;
        UpdateCount(CoinWallet.MapCoins);
    }

    private void OnDisable()
    {
        CoinWallet.MapCoinsChanged -= UpdateCount;
    }

    private void UpdateCount(int count)
    {
        if (coinCountText != null)
            coinCountText.text = "x " + count;
    }
}
