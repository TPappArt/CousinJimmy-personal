using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelPhaseScript : MonoBehaviour
{
    /// <summary>One room of a level that is built from code.</summary>
    public class Cluster
    {
        public readonly EnemyScript[] Enemies;
        public readonly FriendlyScript[] Friends;
        public readonly ShootTarget[] Stash;
        public readonly float SlowTime;

        public Cluster(EnemyScript[] enemies, FriendlyScript[] friends, ShootTarget[] stash, float slowTime)
        {
            Enemies = enemies;
            Friends = friends;
            Stash = stash;
            SlowTime = slowTime;
        }
    }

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
    private Cluster[] builtClusters;

    public void Setup(Vector3[] enterPath, Vector3[] path, float duration, Cluster[] clusters)
    {
        EnterPhaseMovePath = enterPath;
        PhaseMovePath = path;
        PlayerPathDuration = duration;
        builtClusters = clusters;
        allEnemyClusters = new AllEnemyClusters[clusters.Length];

        for (int i = 0; i < clusters.Length; ++i)
            allEnemyClusters[i] = new AllEnemyClusters { AllEnemiesFromCluster = clusters[i].Enemies, AllFriendliesFromCluster = clusters[i].Friends };
    }

    /// <summary>How slow time gets while the enemies of a cluster are alive.</summary>
    public float SlowTimeOf(int clusterIndex)
    {
        return builtClusters == null ? 0.15f : builtClusters[clusterIndex].SlowTime;
    }

    public int CountStash()
    {
        int count = 0;

        if (builtClusters != null)
        {
            foreach (Cluster cluster in builtClusters)
                count += cluster.Stash.Length;
        }

        return count;
    }

    private void Awake()
    {
        if (allPhasePathPoints == null || allEntrPhasePathPoints == null)
            return;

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

        if (builtClusters != null)
        {
            foreach (ShootTarget crate in builtClusters[clusterIndex].Stash)
            {
                if (!crate.IsBroken)
                    return false;
            }
        }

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
