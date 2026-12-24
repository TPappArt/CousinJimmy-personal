using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameWonPanelScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI gatheredCurrencyText;
    [SerializeField] private Button continueButton;

    private int gatheredCurrencyToAnimate = 0;
    private float animGatheredCurrencyTrans = 0f;

    private void Awake()
    {
        continueButton.onClick.AddListener(() =>{
            GameUiManager.Instance.OnGameWonContinueButton();
        });
    }

    public void OnAnimateCurrency(int value, float delay)
    {
        StartCoroutine(OnUpdateCurrencyCo(value, delay));

        GameUiManager.Instance.OnAnimateCurrency(value, 2f);
    }

    private IEnumerator OnUpdateCurrencyCo(int valueToAnimate, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        animGatheredCurrencyTrans = 0f;

        while (animGatheredCurrencyTrans < 1f)
        {
            gatheredCurrencyToAnimate = (int)Mathf.Lerp(0, valueToAnimate, animGatheredCurrencyTrans);
            animGatheredCurrencyTrans += Time.unscaledDeltaTime * 0.5f;
            OnUpdateCurrencyText();
            yield return new WaitForEndOfFrame();
        }

        gatheredCurrencyToAnimate = valueToAnimate;
        OnUpdateCurrencyText();

        yield return null;
    }

    private void OnUpdateCurrencyText()
    {
        gatheredCurrencyText.text = "+" + gatheredCurrencyToAnimate + " <sprite=0>";
    }
}
