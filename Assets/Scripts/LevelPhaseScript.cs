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
        public readonly DriveIn[] Cars;

        public Cluster(EnemyScript[] enemies, FriendlyScript[] friends, ShootTarget[] stash, DriveIn[] cars)
        {
            Enemies = enemies;
            Friends = friends;
            Stash = stash;
            Cars = cars;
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

    /// <summary>How far ahead Jimmy looks, as a part of the whole path.</summary>
    public float LookAhead { get; private set; } = 0.1f;

    /// <summary>His pace between two fights. The steps of a built level are further apart.</summary>
    public float RunPace { get { return builtClusters == null ? 1f : 1.35f; } }

    [HideInInspector] public Vector3[] EnterPhaseMovePath;
    [HideInInspector] public Vector3[] PhaseMovePath;

    private int clusterCleanedCount;
    private int blueprintCluster = -1;
    private Cluster[] builtClusters;

    public void Setup(Vector3[] enterPath, Vector3[] path, float duration, float lookAhead, Cluster[] clusters)
    {
        EnterPhaseMovePath = enterPath;
        PhaseMovePath = path;
        PlayerPathDuration = duration;
        LookAhead = lookAhead;
        builtClusters = clusters;
        allEnemyClusters = new AllEnemyClusters[clusters.Length];

        for (int i = 0; i < clusters.Length; ++i)
            allEnemyClusters[i] = new AllEnemyClusters { AllEnemiesFromCluster = clusters[i].Enemies, AllFriendliesFromCluster = clusters[i].Friends };
    }

    public int ClusterCount { get { return allEnemyClusters.Length; } }

    /// <summary>
    /// The pace of Jimmy while the enemies of a cluster are alive, on top of the slow motion. He
    /// nearly stops at every step of a built level. In the original ones he creeps on, slower
    /// when they take more shots.
    /// </summary>
    public float FightPace(int clusterIndex)
    {
        const float still = 0.12f, slowest = 0.33f, secondsPerShot = 1.6f, secondsAnyway = 2f;

        if (builtClusters != null)
            return still;

        int shots = ShotsFor(clusterIndex);
        float slow = (3f * secondsPerShot + secondsAnyway) / (Mathf.Max(3, shots) * secondsPerShot + secondsAnyway);
        return Mathf.Clamp(slow, slowest, 1f);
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

        Transform step = enemies[0].transform.parent;
        middle = step.InverseTransformPoint(middle);
        middle.x = Mathf.Clamp(middle.x, -2f, 2f);
        middle.y = 3f;
        ShootTarget.Create("blueprint", step, middle, new Vector3(1.3f, 1f, 0.3f), ShootTarget.Kind.Blueprint, gun);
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
        CallWave(clusterIndex, false);

        for (int j = 0; j < allEnemyClusters[clusterIndex].AllFriendliesFromCluster.Length; ++j)
        {
            allEnemyClusters[clusterIndex].AllFriendliesFromCluster[j].OnGetScared();
        }
    }

    /// <summary>Lets the second wave in when the first one is down. True when there is one.</summary>
    public bool CallBackup(int clusterIndex)
    {
        bool anybody = false;

        foreach (EnemyScript enemy in allEnemyClusters[clusterIndex].AllEnemiesFromCluster)
        {
            if (enemy.IsDead)
                continue;

            if (!enemy.IsBackup || enemy.IsHostile)
                return false;

            anybody = true;
        }

        if (anybody)
            CallWave(clusterIndex, true);

        return anybody;
    }

    /// <summary>The wave that was called last came in a car.</summary>
    public bool CarIsComing { get; private set; }

    // They do not all shoot at the same moment: one clock after the other runs out, with time to
    // shoot everybody whose clock is shorter. The throwers begin, and the marked man, who runs
    // away instead, comes last.
    private void CallWave(int clusterIndex, bool isBackup)
    {
        const float firstPart = 0.42f, partPerShot = 0.27f; // of the patience
        const int mostShots = 4;                            // a boss would wait forever
        CarIsComing = false;
        List<EnemyScript> wave = new List<EnemyScript>();

        foreach (EnemyScript enemy in allEnemyClusters[clusterIndex].AllEnemiesFromCluster)
        {
            if (enemy.IsDead || enemy.IsBackup != isBackup)
                continue;

            // Any order, but the throwers at the front and the marked man at the end.
            int place = enemy.IsThrower ? 0 : enemy.IsMarked ? wave.Count : Random.Range(wave.FindAll(a => a.IsThrower).Count, wave.FindIndex(a => a.IsMarked) < 0 ? wave.Count + 1 : wave.Count);
            wave.Insert(place, enemy);
        }

        float shots = isBackup || builtClusters == null ? 0f : builtClusters[clusterIndex].Stash.Length * 0.6f;

        foreach (EnemyScript enemy in wave)
        {
            // The first thrower does not wait at all, the next one until that has been shot.
            if (!enemy.IsThrower)
                shots += Mathf.Min(enemy.Toughness, mostShots);

            enemy.SetClock(enemy.Patience * (firstPart + partPerShot * shots));
            enemy.IsHostile = true;

            // What he throws has to be shot too.
            if (enemy.IsThrower)
                shots += Mathf.Min(enemy.Toughness, mostShots) + 1f;
        }

        if (builtClusters == null)
            return;

        foreach (DriveIn car in builtClusters[clusterIndex].Cars)
        {
            if (car.IsBackup != isBackup)
                continue;

            car.Go();
            CarIsComing |= car.IsFull;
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
