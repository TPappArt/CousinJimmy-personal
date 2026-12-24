using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TurnOnOffUI : MonoBehaviour
{
    [SerializeField] private GameObject allUIObj;
    [SerializeField] private Button onOffUiButton;

    private bool isUIActive;

    private void Awake()
    {
        isUIActive = true;

        onOffUiButton.onClick.AddListener(() => { ToggleUI(); });
    }

    private void ToggleUI()
    {
        isUIActive = !isUIActive;
        allUIObj.SetActive(isUIActive);
    }
}
