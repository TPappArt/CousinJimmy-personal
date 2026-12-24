using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using MoreMountains.NiceVibrations;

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

        GameObject levelPrefab = Instantiate(Resources.Load<GameObject>("LevelsPrefabs/Level_0" + (DataManager.Instance.ReturnFakeLevelIndex() + 1).ToString()));
        levelPrefab.GetComponent<LevelInfoScript>().RequestForLevelInfo();

        helpFingerObj.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (!canShoot)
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
            Ray ray = AimsByTouch() ? AimWithTouch() : AimWithMouse();

            if (Physics.Raycast(ray, out shootHit, Mathf.Infinity, ~ignoreLayerOnFire, QueryTriggerInteraction.Ignore))
            {
                //debugHitCube.position = shootHit.point;

                if (shootHit.transform.tag == "Human")
                {
                    loadValueArrow += Time.unscaledDeltaTime * 2f;

                    if(loadValueArrow >= 1f)
                    {
                        playerScript.ShootAtTarget(shootHit.point);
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

    private static bool IsAimHeld()
    {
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
        OnPlayerFollowEntryPath();

        //FacebookManager.Instance.LogLevelStartEvent(DataManager.Instance.CurrentGlobalData.LevelIndex + 1);
        GameAnalyticsManager.Instance.LogLevelEvent(GameAnalyticsSDK.GAProgressionStatus.Start, DataManager.Instance.ReturnRealLevelIndex());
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

        helpFingerObj.alpha = 0f;
        aimArrow.gameObject.SetActive(false);
        GameUiManager.Instance.OnPhaseComplete(true);

        playerScript.OnHumanStopFollow();
        yield return new WaitForSecondsRealtime(0.5f);
        OnPlayerSlowMo(false, 0f, 0.18f);      
        yield return new WaitForSecondsRealtime(1.5f);
        OnGameOver();
    }

    private void OnGameWon()
    {
        GameUiManager.Instance.OnGameWon(gatheredCurrency);
        //FacebookManager.Instance.LogLevelWonEvent(DataManager.Instance.CurrentGlobalData.LevelIndex + 1);
        GameAnalyticsManager.Instance.LogLevelEvent(GameAnalyticsSDK.GAProgressionStatus.Complete, DataManager.Instance.ReturnRealLevelIndex());
        ++DataManager.Instance.CurrentGlobalData.LevelIndex;
        DataManager.Instance.SaveGlobalData();
    }

    private void OnGameOver()
    {
        GameUiManager.Instance.OnGameOver();
        //FacebookManager.Instance.LogLevelFailedEvent(DataManager.Instance.CurrentGlobalData.LevelIndex + 1);
        GameAnalyticsManager.Instance.LogLevelEvent(GameAnalyticsSDK.GAProgressionStatus.Fail, DataManager.Instance.ReturnRealLevelIndex());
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

        if (allLevelPhases[currentPhaseIndex].CheckIfClusterIsClean(currentClusterIndex))
            OnPlayerSlowMo(true, 1f, 2f);
        else
            OnPlayerSlowMo(true, 0.15f, 2f);

        allLevelPhases[currentPhaseIndex].OnEnemiesHostile(currentClusterIndex);
    }

    public void OnEnemyKill()
    {
        if(allLevelPhases[currentPhaseIndex].CheckIfClusterIsClean(currentClusterIndex))
            OnPlayerSlowMo(true, 1f, 2f);

        gatheredCurrency += 10;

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
