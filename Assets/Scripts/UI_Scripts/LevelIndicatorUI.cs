using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class LevelIndicatorUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private Image[] allLevelPhaseIndicators;
    [SerializeField] private Sprite levelPhaseIndicatorSpriteFull;
    [SerializeField] private DOTweenAnimation[] inAndOutAnim;

    private int lvlIndicatorFullCount;

    public void UpdateLevelIndicator(int levelIndex)
    {
        levelText.text = "LEVEL " + levelIndex.ToString();

        for(int i = 0; i < inAndOutAnim.Length; ++i)
        {
            inAndOutAnim[i].DOPlay();
        }

        UpdatePhaseIndicator();
    }

    public void UpdatePhaseIndicator(bool animOut = false)
    {
        if(animOut)
        {
            for (int i = 0; i < inAndOutAnim.Length; ++i)
            {
                inAndOutAnim[i].DOPlayBackwards();
            }
            //Debug.LogError("ANIMATE");
            return;
        }

        allLevelPhaseIndicators[lvlIndicatorFullCount].sprite = levelPhaseIndicatorSpriteFull;

        lvlIndicatorFullCount++;
    }
}
