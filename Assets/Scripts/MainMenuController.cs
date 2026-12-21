using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
        CreateThirdStageButton();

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

    private void CreateThirdStageButton()
    {
        if (stageSelectPage == null || stageSelectPage.transform.Find("Mission 03 Button") != null)
            return;

        GameObject buttonObject = new GameObject("Mission 03 Button", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(stageSelectPage.transform, false);

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = new Vector2(0f, -150f);
        buttonRect.sizeDelta = new Vector2(310f, 142f);

        Image background = buttonObject.GetComponent<Image>();
        background.color = new Color(0.06f, 0.21f, 0.3f, 0.98f);
        background.raycastTarget = true;

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = background;
        button.onClick.AddListener(LoadThirdStage);

        GameObject labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(buttonObject.transform, false);
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(12f, 8f);
        labelRect.offsetMax = new Vector2(-12f, -8f);

        TextMeshProUGUI label = labelObject.GetComponent<TextMeshProUGUI>();
        label.text = "MISSION 03\nECLIPSE REACTOR\nHIGH RISK";
        label.font = TMP_Settings.defaultFontAsset;
        label.fontSize = 30f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = new Color(0.38f, 0.95f, 1f, 1f);
        label.raycastTarget = false;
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
