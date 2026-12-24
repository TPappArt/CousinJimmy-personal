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
    }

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
