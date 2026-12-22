using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private static bool openStageSelectOnNextLoad;

    [SerializeField] private GameObject mainPage;
    [SerializeField] private GameObject stageSelectPage;
    [SerializeField] private GameObject upgradePage;
    [SerializeField] private TMP_Text totalCoinText;

    private void OnEnable()
    {
        CoinWallet.TotalCoinsChanged += UpdateTotalCoins;
    }

    private void OnDisable()
    {
        CoinWallet.TotalCoinsChanged -= UpdateTotalCoins;
    }

    private void Awake()
    {
        if (openStageSelectOnNextLoad)
        {
            openStageSelectOnNextLoad = false;
            ShowStageSelect();
        }
        else
        {
            ShowMainMenu();
        }
    }

    public static void ShowStageSelectOnNextLoad()
    {
        openStageSelectOnNextLoad = true;
    }

    public void ShowMainMenu()
    {
        SetPages(mainPage, null, null);
    }

    public void ShowStageSelect()
    {
        SetPages(null, stageSelectPage, null);
    }

    public void ShowUpgradeScreen()
    {
        SetPages(null, null, upgradePage);
        UpdateTotalCoins(CoinWallet.TotalCoins);
    }

    public void ResetUpgrades()
    {
        int refund = 0;
        if (upgradePage != null)
        {
            UpgradePurchaseButton[] upgradeButtons = upgradePage.GetComponentsInChildren<UpgradePurchaseButton>(true);
            foreach (UpgradePurchaseButton upgradeButton in upgradeButtons)
                refund += upgradeButton.GetSpentCoinTotal();
        }

        WeaponUpgradeProgress.ResetAll();
        CoinWallet.AddCoins(refund);
    }

    public void LoadFirstStage()
    {
        SceneManager.LoadScene("Map1");
    }

    public void LoadSecondStage()
    {
        SceneManager.LoadScene("map2");
    }

    public void LoadThirdStage()
    {
        SceneManager.LoadScene("map3");
    }

    public void ExitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void SetPages(GameObject activePage, GameObject otherPage, GameObject thirdPage)
    {
        if (mainPage != null) mainPage.SetActive(mainPage == activePage);
        if (stageSelectPage != null) stageSelectPage.SetActive(stageSelectPage == otherPage);
        if (upgradePage != null) upgradePage.SetActive(upgradePage == thirdPage);
    }

    private void UpdateTotalCoins(int total)
    {
        if (totalCoinText != null)
            totalCoinText.text = "TOTAL COINS: " + total;
    }
}
