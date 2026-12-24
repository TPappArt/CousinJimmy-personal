using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using MoreMountains.NiceVibrations;

// Before the others: the bar shows the job that is picked in Start.
[DefaultExecutionOrder(-50)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static bool GameOver;

    [SerializeField] private bool isLevelEditor;
    [SerializeField] private PlayerScript playerScript;
    [SerializeField] private float playerMoveDurationOnEntry;
    private float playerMoveDurationOnPath;
    [SerializeField] private LayerMask ignoreLayerOnFire;
    [SerializeField] private int gatheredCurrency;
    [SerializeField] private RectTransform aimArrow;
    [SerializeField] private Image aimArrowLoadImage;
    [SerializeField] private CanvasGroup helpFingerObj;

    [SerializeField] private LevelPhaseScript[] allLevelPhases;
    [SerializeField] private LevelEndScript levelEndPhase;
    [SerializeField] private GameObject winParticleObj;

    private bool canShoot = false;
    private int currentPhaseIndex = 0;
    private int currentClusterIndex = 0;
    private float timeTransitionValue = 0f;
    private RaycastHit shootHit;
    private float startTimeScale = 0f;
    private float newTimeScale = 0f;
    private Coroutine slowMoCo;
    private Vector2 touchDeltaPos;
    private float aimOnX = 0f;
    private float aimOnY = 0f;
    private float loadValueArrow = 0f;
    private bool aimArrowActive = false;
    private int enemyKillCount = 0;
    private Coroutine enemykillCountCutCoroutine;

    private GameObject level;
    private int ammo;
    private float reloadLeft;
    private int stashSmashed, stashCount;

    /// <summary>Which job of JobCatalog is up.</summary>
    public int JobIndex { get; private set; }
    public JobHud Hud { get; private set; }
    public string FailReason { get; private set; }

    /// <summary>Seconds that the gun and the drink give on top of the patience of the enemies.</summary>
    public float ExtraPatience
    {
        get { return Arsenal.Current.Patience + (Drinks.Has(Drinks.SlowGin) ? 2f : 0f); }
    }

    //[SerializeField] private Transform debugHitCube;

    private void Awake()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // Let the browser drive the frame rate (requestAnimationFrame).
        Application.targetFrameRate = -1;
#else
        Application.targetFrameRate = 120;
#endif
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        Instance = this;
        GameOver = false;
        currentClusterIndex -= 1;

        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
    }

    private void Start()
    {
        if (isLevelEditor)
            return;

        JobStats.Reset();
        FailReason = "They got you first!";
        PickJob(JobCatalog.Next());

        helpFingerObj.gameObject.SetActive(true);
    }

    /// <summary>Puts a job in front of the bar, instead of the one that was there.</summary>
    public void PickJob(int index)
    {
        if (level != null)
            Destroy(level);

        JobIndex = index;
        JobCatalog.Picked = index == DataManager.Instance.CurrentGlobalData.LevelIndex ? -1 : index;
        JobCatalog.Job job = JobCatalog.All[index];

        if (job.Original > 0)
            level = Instantiate(Resources.Load<GameObject>("LevelsPrefabs/Level_0" + job.Original));
        else
            level = JobBuilder.Build(index);

        level.GetComponent<LevelInfoScript>().RequestForLevelInfo();
    }

    // Fills the ring while the crosshair is on something worth shooting.
    private static bool IsTarget(RaycastHit hit)
    {
        return hit.transform.tag == "Human" || hit.collider.GetComponent<ShootTarget>() != null;
    }

    private void Fire()
    {
        ++JobStats.Shots;
        playerScript.ShootAtTarget(shootHit.point);

        if (--ammo <= 0)
            reloadLeft = Arsenal.Current.Reload;

        Hud.ShowAmmo(ammo, Arsenal.Current.Magazine, reloadLeft > 0f);
    }

    private void Reload()
    {
        reloadLeft = 0f;
        ammo = Arsenal.Current.Magazine;
        Hud.ShowAmmo(ammo, ammo, false);
    }

    private void Update()
    {
        if (reloadLeft > 0f && !GameOver)
        {
            reloadLeft -= Time.unscaledDeltaTime;

            if (reloadLeft <= 0f)
                Reload();
        }

        if (!canShoot || GameOver)
        {
            if(aimArrowActive)
            {
                helpFingerObj.alpha = 0f;
                aimArrow.gameObject.SetActive(false);
                aimArrowActive = false;
            }

            return;
        }

        if (IsAimHeld())
        {
            if (!aimArrowActive)
            {
                aimArrow.gameObject.SetActive(true);
                helpFingerObj.alpha = 0f;
                aimArrowActive = true;
            }
            Ray ray = Preview.AutoAims ? AimByItself() : AimsByTouch() ? AimWithTouch() : AimWithMouse();

            if (Physics.Raycast(ray, out shootHit, Mathf.Infinity, ~ignoreLayerOnFire, QueryTriggerInteraction.Ignore))
            {
                //debugHitCube.position = shootHit.point;

                if (IsTarget(shootHit) && reloadLeft <= 0f)
                {
                    loadValueArrow += Time.unscaledDeltaTime / Arsenal.Current.AimTime * (Drinks.Has(Drinks.Espresso) ? 1.33f : 1f);

                    if(loadValueArrow >= 1f)
                    {
                        Fire();
                        loadValueArrow = 0f;
                    }
                }
                else
                {
                    loadValueArrow = 0;
                }
            }
            else
            {
                loadValueArrow = 0;
            }

            aimArrowLoadImage.fillAmount = loadValueArrow;
        }
        else
        {
            if(aimArrowActive)
            {
                aimArrow.gameObject.SetActive(false);
                loadValueArrow = 0;
                aimOnX = 0f;
                aimOnY = 88f;
                aimArrowActive = false;
            }
        }
    }

    // Phones aim by dragging a finger, desktops point with the mouse. The browser
    // build can be either, so there it depends on whether a finger is down.
    private static bool AimsByTouch()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        return false;
#else
        return Input.touchCount > 0;
#endif
    }

    private Ray AimByItself()
    {
        Camera view = CameraManager.Instance.MainCamera;
        Vector3 target;

        if (!Preview.FindTarget(playerScript.transform.position, out target))
            target = view.transform.position + Vector3.up;

        aimArrow.position = view.WorldToScreenPoint(target);
        return new Ray(view.transform.position, target - view.transform.position);
    }

    private static bool IsAimHeld()
    {
        if (Preview.AutoAims)
            return true;

#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        return AimsByTouch() || Input.GetKey(KeyCode.Mouse0);
#else
        return AimsByTouch();
#endif
    }

    private Ray AimWithTouch()
    {
        touchDeltaPos = Input.GetTouch(0).deltaPosition;

        aimOnX += touchDeltaPos.x * 45f * Time.unscaledDeltaTime;
        aimOnY += touchDeltaPos.y * 17f * Time.unscaledDeltaTime;

        aimOnX = Mathf.Clamp(aimOnX, -205f, 205f);
        aimOnY = Mathf.Clamp(aimOnY, -250f, 410f);

        aimArrow.anchoredPosition = new Vector2(aimOnX, aimOnY);

        return CameraManager.Instance.MainCamera.ScreenPointToRay(aimArrow.position);
    }

    private Ray AimWithMouse()
    {
        Vector2 movePos;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            aimArrow.parent.GetComponent<Canvas>().transform as RectTransform,
            Input.mousePosition, null,
            out movePos);

        aimArrow.anchoredPosition = movePos;

        return CameraManager.Instance.MainCamera.ScreenPointToRay(Input.mousePosition);
    }

    public void OnStartGame()
    {
        CameraManager.Instance.OnStartGameCamera();
        JobBuilder.SetMood(JobIndex);
        Hud = JobHud.Create();
        Hud.ShowGoal(JobCatalog.Goal(JobCatalog.All[JobIndex].Type));

        foreach (LevelPhaseScript phase in allLevelPhases)
            stashCount += phase.CountStash();

        Hud.ShowStash(0, stashCount);
        Reload();
        OnPlayerFollowEntryPath();

        //FacebookManager.Instance.LogLevelStartEvent(DataManager.Instance.CurrentGlobalData.LevelIndex + 1);
        GameAnalyticsManager.Instance.LogLevelEvent(GameAnalyticsSDK.GAProgressionStatus.Start, JobIndex + 1);
    }

    private void OnPlayerFollowEntryPath()
    {
        playerScript.OnPathEndedAction = OnPlayerFollowPath;
        playerScript.OnFollowPath(allLevelPhases[currentPhaseIndex].EnterPhaseMovePath, playerMoveDurationOnEntry, 2);

        playerMoveDurationOnPath = allLevelPhases[currentPhaseIndex].PlayerPathDuration;
    }

    private void OnPlayerFollowPath()
    {
        helpFingerObj.alpha = 1f;

        playerScript.OnPathEndedAction = OnPlayerEndFollowPath;
        playerScript.OnFollowPath(allLevelPhases[currentPhaseIndex].PhaseMovePath, playerMoveDurationOnPath, 1);
    }

    private void OnPlayerEndFollowPath()
    {
        OnPlayerSlowMo(false, 1f, 2f);

        helpFingerObj.alpha = 0f;

        allLevelPhases[currentPhaseIndex].OnPhaseClosed();
        currentPhaseIndex++;

        currentClusterIndex = -1;

        if (currentPhaseIndex >= allLevelPhases.Length)
        {
            if (stashSmashed < stashCount)
            {
                FailJob("You left whiskey behind!");
                return;
            }

            //OnGameEnded(true);
            playerScript.OnPathEndedAction = () => OnGameEnded(true);
            playerScript.OnFollowPath(levelEndPhase.PhaseMovePath, 1.5f, 2);
            GameUiManager.Instance.OnPhaseComplete(true);
            return;
        }

        GameUiManager.Instance.OnPhaseComplete();
        OnPlayerFollowEntryPath();
    }

    public void OnPlayerSlowMo(bool allowShoot, float timeScale, float transSpeed)
    {
        canShoot = allowShoot;
        SetTimeScale(timeScale, transSpeed);
    }

    public void FailJob(string reason)
    {
        if (GameOver)
            return;

        FailReason = reason;
        OnGameEnded(false);
    }

    public void OnTargetBroken(bool isKeg)
    {
        gatheredCurrency += isKeg ? 5 : 15;

        if (isKeg)
            return;

        ++stashSmashed;
        Hud.ShowStash(stashSmashed, stashCount);

        if (IsClusterClean())
            OnPlayerSlowMo(true, 1f, 2f);
    }

    // Between two phases there is no cluster, but a last bullet can still be in the air.
    private bool IsClusterClean()
    {
        return currentClusterIndex >= 0 && currentPhaseIndex < allLevelPhases.Length && allLevelPhases[currentPhaseIndex].CheckIfClusterIsClean(currentClusterIndex);
    }

    public void OnGameEnded(bool isWon)
    {
        StartCoroutine(OnGameEndedCo(isWon));
    }

    private IEnumerator OnGameEndedCo(bool isWon)
    {
        if(isWon)
        {
            CameraManager.Instance.OnMenuWinCamera();
            yield return new WaitForSecondsRealtime(1.5f);
            Instantiate(winParticleObj, GameManager.Instance.RequestPlayerScript().transform.position + Vector3.up * 5f, Quaternion.identity);
            OnGameWon();
            yield break;
        }

        if (GameOver)
            yield break;

#if UNITY_ANDROID || UNITY_IOS
        //Handheld.Vibrate();
        MMVibrationManager.ContinuousHaptic(0.5f, 0.5f, 0.5f, HapticTypes.MediumImpact);
#endif
        GameOver = true;
        Preview.Report("job " + (JobIndex + 1) + " lost, " + FailReason);
        Hud.Finish(0);
        EmptyGlass();

        helpFingerObj.alpha = 0f;
        aimArrow.gameObject.SetActive(false);
        GameUiManager.Instance.OnPhaseComplete(true);

        playerScript.OnHumanStopFollow();
        yield return new WaitForSecondsRealtime(0.5f);
        OnPlayerSlowMo(false, 0f, 0.18f);      
        yield return new WaitForSecondsRealtime(1.5f);
        OnGameOver();
    }

    private static void EmptyGlass()
    {
        DataManager.Instance.CurrentGlobalData.Drink = Drinks.None;
        DataManager.Instance.SaveGlobalData();
    }

    private void OnGameWon()
    {
        DataManager data = DataManager.Instance;
        JobStats.FirstTime = JobIndex == data.CurrentGlobalData.LevelIndex;
        JobStats.Stars = JobStats.Count();
        gatheredCurrency += JobStats.Bonus(JobIndex) + JobStats.Headshots * 5;

        if (Drinks.Has(Drinks.LuckyCannoli))
            gatheredCurrency *= 2;

        Hud.Finish(JobStats.Stars);
        Preview.Report("job " + (JobIndex + 1) + " won, stars " + JobStats.Stars + ", cash " + gatheredCurrency + ", shots " + JobStats.Shots
            + ", hits " + JobStats.Hits + ", kills " + JobStats.Kills + ", headshots " + JobStats.Headshots);
        data.CurrentGlobalData.Drink = Drinks.None;
        data.FinishJob(JobIndex, JobStats.Stars);
        JobCatalog.Picked = -1;
        GameUiManager.Instance.OnGameWon(gatheredCurrency);
        //FacebookManager.Instance.LogLevelWonEvent(DataManager.Instance.CurrentGlobalData.LevelIndex + 1);
        GameAnalyticsManager.Instance.LogLevelEvent(GameAnalyticsSDK.GAProgressionStatus.Complete, JobIndex + 1);
        DataManager.Instance.SaveGlobalData();
    }

    private void OnGameOver()
    {
        GameUiManager.Instance.OnGameOver();
        //FacebookManager.Instance.LogLevelFailedEvent(DataManager.Instance.CurrentGlobalData.LevelIndex + 1);
        GameAnalyticsManager.Instance.LogLevelEvent(GameAnalyticsSDK.GAProgressionStatus.Fail, JobIndex + 1);
    }

    private void SetTimeScale(float timeValue, float transSpeed)
    {
        if (slowMoCo != null)
            StopCoroutine(slowMoCo);

        slowMoCo = StartCoroutine(SetTimeScaleCo(timeValue, transSpeed));
    }

    private IEnumerator SetTimeScaleCo(float timeValue, float transSpeed)
    {
        startTimeScale = Time.timeScale;
        newTimeScale = 0f;
        timeTransitionValue = 0f;

        while (timeTransitionValue < 1.1f)
        {
            timeTransitionValue += Time.unscaledDeltaTime * transSpeed;

            newTimeScale = Mathf.Lerp(startTimeScale, timeValue, timeTransitionValue);

            Time.timeScale = newTimeScale;
            Time.fixedDeltaTime = 0.02f * newTimeScale;

            yield return null;
        }

        yield return null;
    }

    public void OnClusterTriggerEnter()
    {
        if (GameOver)
            return;

        ++currentClusterIndex;

        // A quiet moment before every fight: start it with a full magazine.
        Reload();

        if (IsClusterClean())
            OnPlayerSlowMo(true, 1f, 2f);
        else
            OnPlayerSlowMo(true, allLevelPhases[currentPhaseIndex].SlowTimeOf(currentClusterIndex), 2f);

        allLevelPhases[currentPhaseIndex].OnEnemiesHostile(currentClusterIndex);
    }

    public void OnEnemyKill(EnemyScript enemy)
    {
        if(IsClusterClean() && !GameOver)
            OnPlayerSlowMo(true, 1f, 2f);

        gatheredCurrency += enemy.IsBoss ? 60 : 10;
        ++JobStats.Kills;

        ++enemyKillCount;

        if (enemykillCountCutCoroutine != null)
            StopCoroutine(enemykillCountCutCoroutine);

        enemykillCountCutCoroutine = StartCoroutine(CutKillCountCoroutine());

        MMVibrationManager.Haptic(HapticTypes.MediumImpact, true, false);
    }

    private IEnumerator CutKillCountCoroutine()
    {
        if(enemyKillCount >= 2)
            GameUiManager.Instance.OnKillCountText(enemyKillCount);

        yield return new WaitForSecondsRealtime(1.5f);
        enemyKillCount = 0;
        yield return null;
    }

    public void ReciveLevelInfo(LevelPhaseScript[] levelPhases, LevelEndScript endPhase)
    {
        allLevelPhases = levelPhases;
        levelEndPhase = endPhase;
    }

    public HumanScript RequestPlayerScript()
    {
        return playerScript;
    }

    public void RestartScene()
    {
        // A closed browser tab gives no quit event, so progress is saved between levels.
        DataManager.Instance.SaveGlobalData();
        SceneManager.LoadScene(0);
    }
}
