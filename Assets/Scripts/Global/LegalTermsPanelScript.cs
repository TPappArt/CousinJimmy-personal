using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LegalTermsPanelScript : MonoBehaviour
{
    [SerializeField] private Button acceptLegalTermsButton;
    [SerializeField] private Button declineLegalTermsButton;
    [SerializeField] private Button privacyPolicyButton;
    [SerializeField] private Button termsOfServiceButton;

    private CanvasGroup panelCanvasGroup;

    private void Awake()
    {
        panelCanvasGroup = GetComponent<CanvasGroup>();

        acceptLegalTermsButton.onClick.AddListener(() => { OnLegalTermsCallback(true); });
        declineLegalTermsButton.onClick.AddListener(() => { OnLegalTermsCallback(false); });

        privacyPolicyButton.onClick.AddListener(() => { OpenPrivacyPolicyURL(); });
        termsOfServiceButton.onClick.AddListener(() => { OpenTermsOfServiceURL(); });

#if UNITY_IOS
        declineLegalTermsButton.gameObject.SetActive(false);
#endif

    }

    private void Start()
    {
        if(DataManager.Instance.CurrentGlobalData.LegalTermsAccepted == 0)
        {
            panelCanvasGroup.alpha = 1f;
            panelCanvasGroup.interactable = true;
            panelCanvasGroup.blocksRaycasts = true;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OpenPrivacyPolicyURL()
    {
        Application.OpenURL("https://www.pixelwarpstudios.com/sdpprivacypolicy");

        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
    }

    private void OpenTermsOfServiceURL()
    {
        Application.OpenURL("https://www.pixelwarpstudios.com/tos");

        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
    }

    private void OnLegalTermsCallback(bool isAccepted)
    {
        if(isAccepted)
        {
            DataManager.Instance.CurrentGlobalData.LegalTermsAccepted = 1;
            Destroy(gameObject);
        }
        else
        {
            Application.Quit();
        }

        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
    }
}
