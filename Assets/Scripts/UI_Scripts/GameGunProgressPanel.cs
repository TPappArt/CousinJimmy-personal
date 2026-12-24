using System.Collections;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameGunProgressPanel : MonoBehaviour
{
    [Serializable]
    private class AllGunsToUnlockManagement
    {
        public string GunName;
        public Sprite GunFillSprite;
        public Sprite GunFullSprite;
    }

    [SerializeField] private Image gunFillImage;
    [SerializeField] private Image gunFullImage;
    [SerializeField] private TextMeshProUGUI gunNameText;
    [SerializeField] private TextMeshProUGUI gunPercentageText;
    [SerializeField] private GameObject gunBoxObj;
    [SerializeField] private Button continueButton;
    [SerializeField] private TextMeshProUGUI gunEquipedText;
    [SerializeField] private Button equipButton;
    [SerializeField] private AllGunsToUnlockManagement[] allGunsManagement;

    [Header("TEMP")]
    [SerializeField] private HumanItemsManagementHolder humanItemsManagement;

    private float gunFillPercentage;
    private float gunFillAnimTrans;
    private int gunToUnlockIndex = 0;

    private void Awake()
    {
        equipButton.onClick.AddListener(() => {
            humanItemsManagement.OnChangePlayerItem(0, 0, gunToUnlockIndex);
            gunEquipedText.gameObject.SetActive(true);
            equipButton.gameObject.SetActive(false);
        });

        continueButton.onClick.AddListener(() => {
            GameManager.Instance.RestartScene();
        });
    }

    public void OnAnimateGunFill()
    {
        gunToUnlockIndex = DataManager.Instance.ReturnNextGunToUnlockIndex();
        UpdateGunInfoByIndex();
        float gunProgressValue = DataManager.Instance.ReturnAndUpdateUnlockGunProgress(25f);

        StartCoroutine(OnAnimateGunFillCo(gunProgressValue, 1f));
    }

    private void UpdateGunInfoByIndex()
    {
        gunNameText.text = allGunsManagement[gunToUnlockIndex - 1].GunName;
        gunFillImage.sprite = allGunsManagement[gunToUnlockIndex - 1].GunFillSprite;
        gunFullImage.sprite = allGunsManagement[gunToUnlockIndex - 1].GunFullSprite;
    }

    private IEnumerator OnAnimateGunFillCo(float valueToAnimate, float delay)
    {
        gunBoxObj.SetActive(true);

        yield return new WaitForSecondsRealtime(delay);

        gunFillAnimTrans = 0f;

        while (gunFillAnimTrans < 1f)
        {
            gunFillPercentage = Mathf.Lerp(0f, valueToAnimate, gunFillAnimTrans);
            gunFillImage.fillAmount = gunFillPercentage / 100f;
            gunFillAnimTrans += Time.unscaledDeltaTime * 1f;
            OnUpdateCurrencyText();
            yield return null;
        }

        gunFillPercentage = valueToAnimate;
        gunFillPercentage = Mathf.Clamp(gunFillPercentage, 0f, 100f);
        gunFillImage.fillAmount = gunFillPercentage / 100f;
        OnUpdateCurrencyText();

        if(valueToAnimate >= 100f)
        {
            equipButton.gameObject.SetActive(true);
        }

        continueButton.gameObject.SetActive(true);
        yield return null;
    }

    private void OnUpdateCurrencyText()
    {
        gunPercentageText.text = gunFillPercentage.ToString("F0") + "%";
    }
}
