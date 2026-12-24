using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ConsentWindow : MonoBehaviour
{
    [SerializeField] private Image acceptButtonImage;
    [SerializeField] private Color acceptButtonUncheckedColor;
    [SerializeField] private Color acceptButtonCheckedColor;
    [SerializeField] private Button acceptButton;
    [SerializeField] private Toggle acceptToggle;
    [SerializeField] private Button okButton;
    [SerializeField] private Button privacyPolicyButton;

    bool isAccepted = false;

    private void Awake()
    {
        acceptButton.onClick.AddListener(() => { OnAcceptTermsButton(); });
        okButton.onClick.AddListener(() => { OnOkButton(); });

        privacyPolicyButton.onClick.AddListener(() => { OpenPrivacyPolicyURL(); });

    }

    private void OnAcceptTermsButton()
    {
        OnToggleAccept();
        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
    }

    private void OnToggleAccept()
    {
        isAccepted = !isAccepted;
        acceptToggle.isOn = isAccepted;
        okButton.interactable = isAccepted;

        if(isAccepted == true)
            acceptButtonImage.color = acceptButtonCheckedColor;
        else
            acceptButtonImage.color = acceptButtonUncheckedColor;
    }

    private void OnOkButton()
    {
        DataManager.Instance.CurrentGlobalData.LegalTermsAccepted = 1;
        DataManager.Instance.SaveGlobalData();
        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
        gameObject.SetActive(false);
        OnToggleAccept();
    }

    private void OpenPrivacyPolicyURL()
    {
        Application.OpenURL("https://www.pixelwarpstudios.com/cjprivacy");

        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
    }
}
