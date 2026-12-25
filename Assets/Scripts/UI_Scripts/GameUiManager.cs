using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUiManager : MonoBehaviour
{
    public static GameUiManager Instance;

    [SerializeField] private GameObject consentWindowObj;
    [SerializeField] private TextMeshProUGUI currentVersionNumber;
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private Button tapToPlayButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private GameObject gameStartScreen;
    [SerializeField] private GameObject gamePlayCanvasObj;
    [SerializeField] private OptionsPopupScript optionsPanelScript;
    [SerializeField] private LevelIndicatorUI levelIndicatorScript;
    [SerializeField] private ShopUiPanel shopUiPanelScript;
    [SerializeField] private GameWonPanelScript gameWonPanelScript;
    [SerializeField] private GameOverPanelScript gameOverPanelScript;
    public GameObject BloodScreen;
    [SerializeField] private GameObject enemyHeadshotTextPrefab;
    [SerializeField] private TextMeshProUGUI killCountText;
    [SerializeField] private string[] allKillCountTexts;
    [Header("Shop")]
    [SerializeField] private Button[] allShopButtons;

    private int totalStartCurrency = 0;
    private int totalFinalCurrency = 0;
    private float animGatheredCurrencyTrans = 0f;
    private Hideout hideout;

    private void Awake()
    {
        Instance = this;

        tapToPlayButton.onClick.AddListener(() => {
            OnStartGame();
            GameManager.Instance.OnStartGame();
        });

        //Shop
        for (int i = 0; i < allShopButtons.Length; ++i)
        {
            int index = i;
            allShopButtons[i].onClick.AddListener(() => {
                OnToggleShopPanel(true);
                shopUiPanelScript.OpenShop(index);
            });
        }

        string currentVersionString = string.Empty;

#if UNITY_ANDROID
        currentVersionString = "v" + Application.version + " (" + GameVersion.Android_BuildNumber.ToString() + ")";
#elif UNITY_IOS
        currentVersionString = "v" + Application.version + " (" + GameVersion.iOS_BuildNumber.ToString() + ")";
#endif
        currentVersionNumber.text = currentVersionString;
    }

    private void Start()
    {
        totalFinalCurrency = DataManager.Instance.CurrentGlobalData.Currency;
        OnUpdateCurrencyText();
        OpenHideout();

        if (DataManager.Instance.CurrentGlobalData.LegalTermsAccepted == 0)
            OnWithdrawConsent();

        if (DataManager.Instance.CurrentGlobalData.IntroSeen == 0 && !Preview.IsOn)
            StartCoroutine(ShowIntro());
    }

    private IEnumerator ShowIntro()
    {
        yield return Comic.Play("intro");
        DataManager.Instance.CurrentGlobalData.IntroSeen = 1;
        DataManager.Instance.SaveGlobalData();
    }

    // The bar has its own buttons, so the ones of the old start screen go.
    private void OpenHideout()
    {
        tapToPlayButton.gameObject.SetActive(false);
        optionsButton.gameObject.SetActive(false);
        allShopButtons[0].transform.parent.gameObject.SetActive(false);
        gameStartScreen.GetComponentInParent<Canvas>().sortingOrder = 2;

        foreach (Transform child in gameStartScreen.transform)
        {
            // The neon sign over the bar is the title now.
            if (child.name == "TapToPlayText" || child.name == "GameLogo")
                child.gameObject.SetActive(false);
        }

        hideout = Hideout.Create(currencyText);
    }

    public void OnStartJob()
    {
        OnStartGame();
        GameManager.Instance.OnStartGame();
    }

    public void OpenOptions()
    {
        optionsPanelScript.OpenWindow();
    }

    public void OpenClothes()
    {
        gameStartScreen.SetActive(false);
        hideout.Show(false);
        CameraManager.Instance.OnClothesCamera(false);
        OutfitPanel.Open();
    }

    public void CloseClothes()
    {
        OnToggleShopPanel(false);
        hideout.Refresh();
    }

    /// <summary>The shop of the original game, with every piece on its own.</summary>
    public void OpenMix()
    {
        OnToggleShopPanel(true);
        shopUiPanelScript.OpenShop(1);
    }

    public void ShowSavedCurrency()
    {
        totalFinalCurrency = DataManager.Instance.CurrentGlobalData.Currency;
        OnUpdateCurrencyText();
    }

    private void OnStartGame()
    {
        gameStartScreen.SetActive(false);
        tapToPlayButton.enabled = false;

        levelIndicatorScript.UpdateLevelIndicator(GameManager.Instance.JobIndex + 1);
    }

    public void OnGameWon(int gatheredCurrency)
    {
        gameWonPanelScript.gameObject.SetActive(true);
        gameWonPanelScript.OnAnimateCurrency(gatheredCurrency, 0.5f);
    }

    public void OnGameWonContinueButton()
    {
        GameManager.Instance.Hud.gameObject.SetActive(false);

        gameWonPanelScript.gameObject.SetActive(false);

        if (!BlueprintPage.Show(Blueprints.WorkedOn, LeaveJob))
            LeaveJob();
    }

    private void LeaveJob()
    {
        if (Outfits.WonNow.Count > 0)
            NewOutfitPage.Show(() => StartCoroutine(LeaveJobCo()));
        else
            StartCoroutine(LeaveJobCo());
    }

    private IEnumerator LeaveJobCo()
    {
        if (JobStats.FirstTime)
            yield return Comic.Play(StoryCatalog.ComicAfter(GameManager.Instance.JobIndex));

        GameManager.Instance.RestartScene();
    }

    public void OnGameOver()
    {
        gameOverPanelScript.gameObject.SetActive(true);

        TextMeshProUGUI[] texts = gameOverPanelScript.GetComponentsInChildren<TextMeshProUGUI>();

        foreach (TextMeshProUGUI text in texts)
        {
            if (text.name == "SyndicateEliminatedText")
                text.text = GameManager.Instance.FailReason;
        }
    }

    public void OnToggleShopPanel(bool toggle)
    {
        gameStartScreen.SetActive(!toggle);
        hideout.Show(!toggle);
        shopUiPanelScript.gameObject.SetActive(toggle);

        if (toggle)
            CameraManager.Instance.OnClothesCamera(true);
        else
            CameraManager.Instance.OnMenuWinCamera();
    }

    public void OnAnimateCurrency(int value, float delay)
    {
        DataManager.Instance.CurrentGlobalData.Currency += value;
        StartCoroutine(OnUpdateCurrencyCo(value, delay));
    }

    private IEnumerator OnUpdateCurrencyCo(int valueToAnimate, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        animGatheredCurrencyTrans = 0f;
        totalStartCurrency = totalFinalCurrency;

        while (animGatheredCurrencyTrans < 1f)
        {
            totalFinalCurrency = (int)Mathf.Lerp(totalStartCurrency, totalStartCurrency + valueToAnimate, animGatheredCurrencyTrans);
            animGatheredCurrencyTrans += Time.unscaledDeltaTime * 0.5f;
            OnUpdateCurrencyText();
            yield return new WaitForEndOfFrame();
        }

        totalFinalCurrency = totalStartCurrency + valueToAnimate;
        DataManager.Instance.CurrentGlobalData.Currency = totalFinalCurrency;
        OnUpdateCurrencyText();

        yield return null;
    }

    private void OnUpdateCurrencyText()
    {
        currencyText.text = totalFinalCurrency + " <sprite=0>";
    }

    public void OnPhaseComplete(bool animOut = false)
    {
        levelIndicatorScript.UpdatePhaseIndicator(animOut);
    }

    public void InitHeadshotText(Vector3 pos)
    {
        Transform headshotText = Instantiate(enemyHeadshotTextPrefab).transform;
        headshotText.SetParent(gamePlayCanvasObj.transform);
        headshotText.SetSiblingIndex(0);
        headshotText.position = CameraManager.Instance.MainCamera.WorldToScreenPoint(pos + new Vector3(0f, 0.5f, 0f));
    }

    public void OnKillCountText(int killCount)
    {
        killCountText.gameObject.SetActive(false);
        killCountText.gameObject.SetActive(true);

        if(killCount - 2 < 5)
            killCountText.text = allKillCountTexts[killCount - 2];
        else
            killCountText.text = allKillCountTexts[allKillCountTexts.Length - 1];
    }

    public void OnWithdrawConsent()
    {
        consentWindowObj.SetActive(true);
    }
}
