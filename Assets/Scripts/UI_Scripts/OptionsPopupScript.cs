using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MoreMountains.NiceVibrations;

public class OptionsPopupScript : GenericPopupScript
{
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Toggle hapticsToggle;
    [SerializeField] private Toggle bloodToggle;
    [SerializeField] private Button rateUsButton;
    [SerializeField] private Button withdrawConsentButton;
    [SerializeField] private Button restorePurchasesButton;

    //protected override void Awake()
    //{
    //    base.Awake();
    //}

    protected override void Start()
    {
        base.Start();
        UpdateTogglesByDataSaved();

        rateUsButton.onClick.AddListener(() =>
        {
            OnRateUsButton();
        });

        soundToggle.onValueChanged.AddListener(delegate {

            SoundToggleBool();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        musicToggle.onValueChanged.AddListener(delegate {

            MusicToggleBool();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        hapticsToggle.onValueChanged.AddListener(delegate {

            HapticsToggleBool();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        bloodToggle.onValueChanged.AddListener(delegate {

            //MusicToggleBool();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        withdrawConsentButton.onClick.AddListener(() =>
        {
            GameUiManager.Instance.OnWithdrawConsent();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        restorePurchasesButton.onClick.AddListener(() =>
        {
            //GameManagerUI.Instance.OnRestorePurchases();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        CheckRestorePurchaseButton();
        AddResetButton();
    }

    #region Reset

    private GameObject resetQuestion;

    // The web version has no store page, no ads to agree to and nothing to restore, so those
    // buttons make room for this one.
    private void AddResetButton()
    {
#if UNITY_WEBGL
        restorePurchasesButton.gameObject.SetActive(false);
        withdrawConsentButton.gameObject.SetActive(false);
        rateUsButton.gameObject.SetActive(false);
        RectTransform place = (RectTransform)rateUsButton.transform;
#else
        RectTransform place = (RectTransform)restorePurchasesButton.transform;
#endif
        Button reset = CopyButton(place.parent, "Reset game", () => resetQuestion.SetActive(true));
        ((RectTransform)reset.transform).anchoredPosition = place.anchoredPosition
            - (restorePurchasesButton.gameObject.activeSelf ? new Vector2(0f, 72f) : Vector2.zero);

        BuildResetQuestion(withdrawConsentButton.transform.parent);
    }

    private void BuildResetQuestion(Transform parent)
    {
        Image back = new GameObject("ResetQuestion", typeof(RectTransform)).AddComponent<Image>();
        back.color = new Color(BarUi.Dark.r, BarUi.Dark.g, BarUi.Dark.b, 1f);
        back.rectTransform.SetParent(parent, false);
        back.rectTransform.sizeDelta = new Vector2(400f, 330f);
        back.rectTransform.anchoredPosition = new Vector2(0f, 20f);
        resetQuestion = back.gameObject;

        TextMeshProUGUI question = Instantiate(restorePurchasesButton.GetComponentInChildren<TextMeshProUGUI>(true), back.transform);
        question.color = Color.white;
        question.text = "Start all over?\n<size=70%>Your money, guns, blueprints, stars and the whole story will be gone.</size>";
        question.enableAutoSizing = true;
        question.fontSizeMin = 14f;
        question.fontSizeMax = 34f;
        question.rectTransform.sizeDelta = new Vector2(350f, 140f);
        question.rectTransform.anchoredPosition = new Vector2(0f, 78f);

        Button keep = CopyButton(back.transform, "Keep playing", () => resetQuestion.SetActive(false));
        ((RectTransform)keep.transform).anchoredPosition = new Vector2(0f, -40f);

        Button yes = CopyButton(back.transform, "Yes, start over", () => StartCoroutine(StartOver()));
        ((RectTransform)yes.transform).anchoredPosition = new Vector2(0f, -115f);
        yes.GetComponent<Image>().sprite = rateUsButton.GetComponent<Image>().sprite;

        resetQuestion.SetActive(false);
    }

    private Button CopyButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick)
    {
        Button button = Instantiate(restorePurchasesButton, parent);
        button.name = label;
        button.gameObject.SetActive(true);
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(() => SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound));
        button.onClick.AddListener(onClick);
        button.GetComponentInChildren<TextMeshProUGUI>(true).text = label;
        return button;
    }

    private IEnumerator StartOver()
    {
        DataManager.Instance.ResetGame();
        yield return Comic.Play("intro");
        DataManager.Instance.CurrentGlobalData.IntroSeen = 1;
        GameManager.Instance.RestartScene();
    }

    #endregion

    private void SoundToggleBool()
    {
        bool isOn = !soundToggle.isOn;

        if(isOn)
            DataManager.Instance.CurrentGlobalData.SoundValue = 1;
        else
            DataManager.Instance.CurrentGlobalData.SoundValue = 0;
    }

    private void MusicToggleBool()
    {
        bool isOn = !musicToggle.isOn;

        if (isOn)
        {
            SoundManager.Instance.PlayMusic(SoundManager.MusicType.GameplayMusic);

            SoundManager.Instance.SetMusicVolume(0.012f);
            SoundManager.Instance.OnUnMuteMusic();
            DataManager.Instance.CurrentGlobalData.MusicValue = 1;
        }
        else
        {
            SoundManager.Instance.OnMuteMusic();
            DataManager.Instance.CurrentGlobalData.MusicValue = 0;
        }
    }

    private void HapticsToggleBool()
    {
        bool isOn = !hapticsToggle.isOn;

        if (isOn)
        {
            DataManager.Instance.CurrentGlobalData.HapticsValue = 1;
            MMVibrationManager.SetHapticsActive(true);
        }
        else
        {
            DataManager.Instance.CurrentGlobalData.HapticsValue = 0;
            MMVibrationManager.SetHapticsActive(false);
        }
    }

    private void UpdateTogglesByDataSaved()
    {
        if (DataManager.Instance.CurrentGlobalData.MusicValue == 0)
            musicToggle.isOn = true;

        if (DataManager.Instance.CurrentGlobalData.SoundValue == 0)
            soundToggle.isOn = true;

        if (DataManager.Instance.CurrentGlobalData.HapticsValue == 0)
        {
            hapticsToggle.isOn = true;
            MMVibrationManager.SetHapticsActive(false);
        }
    }

    private void OnRateUsButton()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

#if UNITY_IOS
        Application.OpenURL("https://apps.apple.com/");
#elif UNITY_ANDROID
        Application.OpenURL("https://play.google.com/store/");
#endif

    }

    public void CheckRestorePurchaseButton()
    {
        if (Application.platform == RuntimePlatform.Android || DataManager.Instance.CurrentGlobalData.PurchasesRestored == 1)
        {
            restorePurchasesButton.gameObject.SetActive(false);
        }
    }
}
