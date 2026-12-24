using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelEndScript : MonoBehaviour
{
    [SerializeField] private Transform[] allPhasePathPoints;
    [HideInInspector] public Vector3[] PhaseMovePath;

    private void Awake()
    {
        PhaseMovePath = new Vector3[allPhasePathPoints.Length];

        for (int i = 0; i < allPhasePathPoints.Length; ++i)
        {
            PhaseMovePath[i] = allPhasePathPoints[i].position;
            PhaseMovePath[i].y = 0.5f;
        }
    }
}
