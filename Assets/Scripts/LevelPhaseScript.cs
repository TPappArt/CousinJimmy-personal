using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelPhaseScript : MonoBehaviour
{
    [System.Serializable]
    private class AllEnemyClusters
    {
        [SerializeField] private string name;
        public EnemyScript[] AllEnemiesFromCluster;
        public FriendlyScript[] AllFriendliesFromCluster;
    }

    public float PlayerPathDuration = 4;
    [SerializeField] private Transform[] allEntrPhasePathPoints;
    [SerializeField] private Transform[] allPhasePathPoints;
    [SerializeField] private AllEnemyClusters[] allEnemyClusters;

    [HideInInspector] public Vector3[] EnterPhaseMovePath;
    [HideInInspector] public Vector3[] PhaseMovePath;

    private int clusterCleanedCount;

    private void Awake()
    {
        PhaseMovePath = new Vector3[allPhasePathPoints.Length];

        for(int i = 0; i < allPhasePathPoints.Length; ++i)
        {
            PhaseMovePath[i] = allPhasePathPoints[i].position;
            PhaseMovePath[i].y = 0.5f;
        }

        EnterPhaseMovePath = new Vector3[allEntrPhasePathPoints.Length];

        for (int i = 0; i < allEntrPhasePathPoints.Length; ++i)
        {
            EnterPhaseMovePath[i] = allEntrPhasePathPoints[i].position;
            EnterPhaseMovePath[i].y = 0.5f;
        }
    }

    public void OnEnemiesHostile(int clusterIndex)
    {
        for (int i = 0; i < allEnemyClusters[clusterIndex].AllEnemiesFromCluster.Length; ++i)
        {
            allEnemyClusters[clusterIndex].AllEnemiesFromCluster[i].IsHostile = true;
        }

        for (int j = 0; j < allEnemyClusters[clusterIndex].AllFriendliesFromCluster.Length; ++j)
        {
            allEnemyClusters[clusterIndex].AllFriendliesFromCluster[j].OnGetScared();
        }
    }

    public bool CheckIfClusterIsClean(int clusterIndex)
    {
        clusterCleanedCount = 0;

        for (int i = 0; i < allEnemyClusters[clusterIndex].AllEnemiesFromCluster.Length; ++i)
        {
            if (allEnemyClusters[clusterIndex].AllEnemiesFromCluster[i].IsDead)
                ++clusterCleanedCount;
        }

        if (clusterCleanedCount == allEnemyClusters[clusterIndex].AllEnemiesFromCluster.Length)
            return true;
        else
            return false;
    }

    public void OnPhaseClosed()
    {
        StartCoroutine(OnPhaseClosedCo());
    }

    private IEnumerator OnPhaseClosedCo()
    {
        yield return new WaitForSecondsRealtime(0.5f);

        gameObject.SetActive(false);

        yield return null;
    }
}
