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
    private int blueprintCluster = -1;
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

    public int ClusterCount { get { return allEnemyClusters.Length; } }

    /// <summary>
    /// How slow time gets while the enemies of a cluster are alive: the more shots they take,
    /// the slower Jimmy walks towards them. They wait longer for each other too.
    /// </summary>
    public float SlowTimeOf(int clusterIndex)
    {
        const float normal = 0.15f, slowest = 0.05f, secondsPerShot = 1.6f, secondsAnyway = 2f;
        int shots = ShotsFor(clusterIndex);
        float slow = normal * (3f * secondsPerShot + secondsAnyway) / (Mathf.Max(3, shots) * secondsPerShot + secondsAnyway);
        return Mathf.Clamp(slow, slowest, builtClusters == null ? normal : builtClusters[clusterIndex].SlowTime);
    }

    private int ShotsFor(int clusterIndex)
    {
        // The whiskey crates in the room take a shot each too.
        int shots = builtClusters == null ? 0 : builtClusters[clusterIndex].Stash.Length;

        foreach (EnemyScript enemy in allEnemyClusters[clusterIndex].AllEnemiesFromCluster)
            shots += enemy.Toughness;

        return shots;
    }

    /// <summary>
    /// Everybody who has no toughness yet gets the next one of the pattern, such as "112".
    /// The count goes on from phase to phase.
    /// </summary>
    public void Toughen(string pattern, ref int count)
    {
        foreach (AllEnemyClusters cluster in allEnemyClusters)
        {
            foreach (EnemyScript enemy in cluster.AllEnemiesFromCluster)
            {
                if (enemy.Toughness == 0)
                    enemy.Toughen(pattern[count++ % pattern.Length] - '0');
            }
        }
    }

    /// <summary>Hangs a blueprint in the air over a fight.</summary>
    public void PlaceBlueprint(int clusterIndex, int gun)
    {
        EnemyScript[] enemies = allEnemyClusters[clusterIndex].AllEnemiesFromCluster;

        if (enemies.Length == 0)
            return;

        Vector3 middle = Vector3.zero;

        foreach (EnemyScript enemy in enemies)
            middle += enemy.StandsAt / enemies.Length;

        middle.x = Mathf.Clamp(middle.x, transform.position.x - 2f, transform.position.x + 2f);
        middle.y = enemies[0].StandsAt.y + 3.5f;
        ShootTarget.Create("blueprint", transform, transform.InverseTransformPoint(middle), new Vector3(1.3f, 1f, 0.3f), ShootTarget.Kind.Blueprint, gun);
        blueprintCluster = clusterIndex;
    }

    public bool HasBlueprint(int clusterIndex)
    {
        return blueprintCluster == clusterIndex;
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
        const float secondsPerShot = 0.8f;
        float extra = (ShotsFor(clusterIndex) - allEnemyClusters[clusterIndex].AllEnemiesFromCluster.Length) * secondsPerShot;

        for (int i = 0; i < allEnemyClusters[clusterIndex].AllEnemiesFromCluster.Length; ++i)
        {
            allEnemyClusters[clusterIndex].AllEnemiesFromCluster[i].GiveTime(extra);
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
