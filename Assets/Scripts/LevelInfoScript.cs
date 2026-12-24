using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelInfoScript : MonoBehaviour
{
    [SerializeField] private LevelPhaseScript[] allLevelPhases;
    [SerializeField] private LevelEndScript levelEndPhase;

    public void RequestForLevelInfo()
    {
        GameManager.Instance.ReciveLevelInfo(allLevelPhases, levelEndPhase);
    }
}
