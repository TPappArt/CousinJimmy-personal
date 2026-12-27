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
    private const float fightTime = 0.15f;      // how fast time goes during a fight
    private const float dragSpeed = 1.5f;       // how much further than the finger the crosshair goes
    private const float directAimFrom = 0.45f;  // part of the screen height
    private const float aboveFinger = 70f;
    private const float aimHelp = 0.22f;        // metres
    private const float looseAim = 0.55f;       // how fast the ring fills when the crosshair is only near him
    private const float friendAim = 0.5f;       // and on a bystander
    private const float middleOfHead = 0.5f;    // part of its radius that counts as a headshot
    private const float ringDrain = 1.5f;       // rings a second

    private const float lagPerWeight = 0.06f;   // seconds the crosshair trails behind
    private const float swayAnyway = 10f, swayPerWeight = 7f; // canvas units
    private const float kick = 14f;
    private const float aboveHead = 3.3f;       // metres
    private static readonly Color coolColor = new Color(0.45f, 0.45f, 0.45f, 0.8f);
    private Color ringColor;
    private const float fastestAim = 1400f;     // canvas units a second, divided by the weight

    private Vector2 aimPosition = new Vector2(0f, 88f); // where the player wants to aim
    private Vector2 crosshair = new Vector2(0f, 88f);   // where the gun has got to
    private Vector2 aimVelocity;
    private Vector2 lastFinger;
    private int aimFinger = -1, dodgeFinger = -1;
    private bool touchWasUsed, mouseHasMoved;
    private Vector3 firstMousePosition;
    private float loadValueArrow = 0f;
    private bool aimArrowActive = false;
    private int enemyKillCount = 0;
    private Coroutine enemykillCountCutCoroutine;

    private GameObject level;
    private float coolsFor; // seconds until the gun can fire again
    private int stashSmashed, stashCount;
    private int dodges;
    private bool hasWarned;
    private bool wasOnFriend, isLoose, isOnHead;
    private int fights, pigeonAt; // the pigeon comes to this fight, 0: not today

    /// <summary>Which job of JobCatalog is up.</summary>
    public int JobIndex { get; private set; }
    public JobHud Hud { get; private set; }
    public string FailReason { get; private set; }

    public const string ShotFirst = "They got you first!";

    /// <summary>Jimmy has his gun up.</summary>
    public bool IsFighting { get { return canShoot && !GameOver; } }

    /// <summary>Seconds that the gun and the drink give on top of the patience of the enemies.</summary>
    public float ExtraPatience
    {
        get { return Arsenal.PatienceFor(Arsenal.Current) + (Drinks.Has(Drinks.SlowGin) ? 2f : 0f); }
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
        firstMousePosition = Input.mousePosition;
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

        ringColor = aimArrowLoadImage.color;
        JobStats.Reset();
        FailReason = ShotFirst;
        PickJob(JobCatalog.Next());
        SniperCatalog.Refresh();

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

        JobBuilder.Whiten(level, job.Type == JobType.Blackout);
        level.GetComponent<LevelInfoScript>().RequestForLevelInfo();
    }

    // Fills the ring while the crosshair is on something worth shooting.
    private static bool IsTarget(RaycastHit hit)
    {
        return hit.transform.tag == "Human" || hit.transform.tag == "BreakableItem" || hit.collider.GetComponent<ShootTarget>() != null;
    }

    private void Fire()
    {
        ++JobStats.Shots;
        playerScript.ShootAtTarget(shootHit.point, shootHit.collider, isOnHead);
        Thrown thrown = shootHit.collider.GetComponent<Thrown>();

        if (thrown != null)
            thrown.Hold();

        ShootTarget target = shootHit.collider.GetComponent<ShootTarget>();

        if (target != null && target.Armour != null)
            target.Armour.Hold();

        // The gun jumps up, and needs a moment before the next shot.
        coolsFor = Arsenal.Current.Cooldown;
        crosshair.y += kick * Arsenal.Current.Weight;
    }

    private void Update()
    {
        coolsFor = Mathf.Max(0f, coolsFor - Time.unscaledDeltaTime);

        if (!canShoot || GameOver)
        {
            if (aimArrowActive)
                helpFingerObj.alpha = 0f;

            ShowCrosshair(false);
            return;
        }

        ReadDodge();

        if (!IsAimHeld())
        {
            loadValueArrow = 0f;
            aimArrowLoadImage.fillAmount = 0f;
            aimFinger = -1;

            // A mouse shows where it points before the button goes down.
            bool hovers = MouseIsUsed();
            ShowCrosshair(hovers);

            if (hovers)
            {
                AimWithMouse();
                SwingGun();
            }

            return;
        }

        helpFingerObj.alpha = 0f;
        ShowCrosshair(true);

        if (Preview.AutoAims)
            AimByItself();
        else if (AimsByTouch())
            AimWithTouch();
        else
            AimWithMouse();

        SwingGun();
        Color ring = ringColor;
        Ray ray = CameraManager.Instance.MainCamera.ScreenPointToRay(aimArrow.position);

        if (playerScript.IsDodging)
        {
            loadValueArrow = 0f;
        }
        else if (coolsFor > 0f)
        {
            loadValueArrow = 0f;
        }
        else if (FindTarget(ray))
        {
            // Slipping onto a bystander does not cost him his life at once.
            HumanBodyPartScript part = shootHit.collider.GetComponent<HumanBodyPartScript>();
            bool isFriend = part != null && part.HumanParentScript is FriendlyScript;

            if (isFriend && !wasOnFriend)
                loadValueArrow = 0f;

            wasOnFriend = isFriend;
            loadValueArrow += Time.unscaledDeltaTime / Arsenal.Current.AimTime * (Drinks.Has(Drinks.Espresso) ? 1.33f : 1f) * (isFriend ? friendAim : isLoose ? looseAim : 1f);
            ring = isFriend ? BarUi.Red : isOnHead ? BarUi.Gold : ringColor;

            if (loadValueArrow >= 1f)
            {
                Fire();
                loadValueArrow = 0f;
            }
        }
        else
        {
            // Slipping off for a moment does not throw the whole ring away.
            loadValueArrow = Mathf.Max(0f, loadValueArrow - Time.unscaledDeltaTime * ringDrain);
        }

        // While the gun cools down the ring runs empty in grey. Gold is a headshot, red a bystander.
        aimArrowLoadImage.color = coolsFor > 0f ? coolColor : ring;
        aimArrowLoadImage.fillAmount = coolsFor > 0f ? coolsFor / Arsenal.Current.Cooldown : loadValueArrow;
    }

    // Nobody holds a gun quite still. The crosshair drifts slowly, up and down like breathing and
    // a little to the sides, more with a heavy gun.
    private static Vector2 Breath()
    {
        float t = Time.unscaledTime, size = (swayAnyway + swayPerWeight * Arsenal.Current.Weight) * Preview.Sway;
        return new Vector2(Mathf.Sin(t * 0.83f) * 0.55f + Mathf.Sin(t * 1.37f + 1f) * 0.25f, Mathf.Sin(t * 1.9f) * 0.8f + Mathf.Sin(t * 0.61f) * 0.2f) * size;
    }

    // The button on the screen, the space bar or the right mouse button.
    private void ReadDodge()
    {
        bool wants = Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(1)
            || Input.touchCount == 0 && Input.GetMouseButtonDown(0) && Hud.IsOnDodge(Input.mousePosition)
            || Preview.AutoDodges && playerScript.ThreatIn < 0.5f;

        for (int i = 0; i < Input.touchCount; ++i)
        {
            Touch touch = Input.GetTouch(i);

            if (touch.phase == TouchPhase.Began && Hud.IsOnDodge(touch.position))
            {
                wants = true;
                dodgeFinger = touch.fingerId;
            }
            else if (touch.fingerId == dodgeFinger && (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled))
            {
                dodgeFinger = -1;
            }
        }

        if (!wants || !playerScript.Dodge())
            return;

        ++dodges;
        Reward(playerScript.transform.position + Vector3.up * 3f, Blueprints.ForDodge, 0);
        Hud.ShowGoal("That was close!\nYour only dodge is gone.");

        // Everybody else is surprised, so he has a moment to shoot back.
        foreach (EnemyScript enemy in FindObjectsOfType<EnemyScript>())
            enemy.Surprise();
    }

    // The finger that is not on the dodge button. It stays the same one while it is down.
    private bool FindAimTouch(out Touch aim)
    {
        aim = default(Touch);
        bool found = false;

        for (int i = 0; i < Input.touchCount; ++i)
        {
            Touch touch = Input.GetTouch(i);

            if (touch.fingerId == dodgeFinger || found && touch.fingerId != aimFinger)
                continue;

            aim = touch;
            found = true;
        }

        return found;
    }

    // The crosshair follows the finger as quickly as the weight of the gun allows.
    private void SwingGun()
    {
        float weight = Arsenal.Current.Weight;
        crosshair = Vector2.SmoothDamp(crosshair, aimPosition, ref aimVelocity, weight * lagPerWeight, fastestAim / weight, Mathf.Max(Time.unscaledDeltaTime, 0.0001f));
        aimArrow.anchoredPosition = crosshair + Breath();
    }

    private void ShowCrosshair(bool visible)
    {
        if (aimArrowActive == visible)
            return;

        aimArrowActive = visible;
        aimArrow.gameObject.SetActive(visible);
    }

    // What is right under the crosshair counts first. A near miss counts too, but never
    // for a bystander, and never for somebody behind a wall.
    private bool FindTarget(Ray ray)
    {
        isLoose = isOnHead = false;
        bool hitsSomething = Physics.Raycast(ray, out shootHit, Mathf.Infinity, ~ignoreLayerOnFire, QueryTriggerInteraction.Ignore);

        if (hitsSomething && IsTarget(shootHit))
        {
            isOnHead = IsMiddleOfHead(ray, shootHit.collider);
            return true;
        }

        RaycastHit near;

        if (!Physics.SphereCast(ray, aimHelp, out near, 60f, ~ignoreLayerOnFire, QueryTriggerInteraction.Ignore))
            return false;

        HumanBodyPartScript part = near.collider.GetComponent<HumanBodyPartScript>();
        bool isEnemy = part != null && part.HumanParentScript is EnemyScript;

        ShootTarget thing = near.collider.GetComponent<ShootTarget>();

        if (!isEnemy && (thing == null || thing.Is == ShootTarget.Kind.Property))
            return false;

        shootHit = near;
        isLoose = isEnemy;
        return true;
    }

    private static bool IsMiddleOfHead(Ray ray, Collider what)
    {
        HumanBodyPartScript part = what.GetComponent<HumanBodyPartScript>();
        EnemyScript enemy = part == null || !part.isEnemyHead ? null : part.HumanParentScript as EnemyScript;

        if (enemy == null || enemy.IsArmoured)
            return false;

        Vector3 size = what.bounds.extents;
        float beside = Vector3.Cross(ray.direction, what.bounds.center - ray.origin).magnitude;
        return beside < Mathf.Min(size.x, size.y, size.z) * middleOfHead;
    }

    // Phones aim by dragging a finger, desktops point with the mouse. The browser
    // build can be either, so there it depends on whether a finger is down.
    private bool AimsByTouch()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        return false;
#else
        Touch touch;
        return FindAimTouch(out touch);
#endif
    }

    private void AimByItself()
    {
        Camera view = CameraManager.Instance.MainCamera;
        Vector3 target;

        if (Preview.FindTarget(playerScript.transform.position, out target))
            aimPosition = aimArrow.parent.InverseTransformPoint(view.WorldToScreenPoint(target));
    }

    private bool IsAimHeld()
    {
        if (Preview.AutoAims)
            return true;

#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        return AimsByTouch() || MouseIsUsed() && Input.GetKey(KeyCode.Mouse0);
#else
        return AimsByTouch();
#endif
    }

    // Browsers also report a finger as a mouse, sometimes just after it was lifted.
    private bool MouseIsUsed()
    {
#if UNITY_WEBGL || UNITY_EDITOR || UNITY_STANDALONE
        if (Input.touchCount > 0)
            touchWasUsed = true;

        if (Input.mousePosition != firstMousePosition)
            mouseHasMoved = true;

        return mouseHasMoved && !touchWasUsed;
#else
        return false;
#endif
    }

    // Low on the screen a drag moves the crosshair from where it was, equally far in every
    // direction. A finger that comes down among the enemies takes the crosshair along.
    private void AimWithTouch()
    {
        Touch touch;

        if (!FindAimTouch(out touch))
            return;

        RectTransform canvas = (RectTransform)aimArrow.parent;
        Vector2 half = canvas.rect.size * 0.5f;
        float unitsPerPixel = canvas.rect.width / Screen.width;
        Vector2 finger = touch.position * unitsPerPixel - half;

        if (touch.fingerId != aimFinger)
        {
            aimFinger = touch.fingerId;
            touchWasUsed = true;
            aimPosition = crosshair;
            aimVelocity = Vector2.zero;

            if (touch.position.y > Screen.height * directAimFrom)
                aimPosition = finger + Vector2.up * aboveFinger;
        }
        else
        {
            aimPosition += (finger - lastFinger) * dragSpeed;
        }

        lastFinger = finger;
        aimPosition.x = Mathf.Clamp(aimPosition.x, -half.x + 15f, half.x - 15f);
        aimPosition.y = Mathf.Clamp(aimPosition.y, -half.y * 0.6f, half.y * 0.85f);
    }

    private void AimWithMouse()
    {
        Vector2 movePos;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            aimArrow.parent.GetComponent<Canvas>().transform as RectTransform,
            Input.mousePosition, null,
            out movePos);

        aimPosition = movePos;
    }

    public void OnStartGame()
    {
        CameraManager.Instance.OnStartGameCamera();
        JobBuilder.SetMood(JobIndex, JobCatalog.All[JobIndex].Type == JobType.Blackout);
        Hud = JobHud.Create();
        Hud.ShowHearts(PlayerScript.FullHearts);
        Hud.ShowGoal(JobCatalog.Goal(JobCatalog.All[JobIndex].Type));

        foreach (LevelPhaseScript phase in allLevelPhases)
            stashCount += phase.CountStash();

        int count = 0;

        foreach (LevelPhaseScript phase in allLevelPhases)
            phase.Toughen(JobCatalog.All[JobIndex].Muscle, ref count);

        Hud.ShowStash(0, stashCount);
        pigeonAt = Preview.WantsPigeon ? 1 : Random.value < 0.6f ? Random.Range(1, 5) : 0;
        Blueprints.StartJob();
        Outfits.StartJob();
        HidePrize(ShootTarget.Kind.Blueprint, Blueprints.OnMap());
        HidePrize(ShootTarget.Kind.Suitcase, Outfits.OnMap());
        OnPlayerFollowEntryPath();

        //FacebookManager.Instance.LogLevelStartEvent(DataManager.Instance.CurrentGlobalData.LevelIndex + 1);
        GameAnalyticsManager.Instance.LogLevelEvent(GameAnalyticsSDK.GAProgressionStatus.Start, JobIndex + 1);
    }

    /// <summary>Up on a roof instead. The mission does everything until it is won or lost.</summary>
    public void OnStartSniper()
    {
        SniperCatalog.Contract contract = SniperCatalog.All[SniperCatalog.Now];
        Destroy(level);
        JobBuilder.SetMood(contract.After - 1, false);
        Hud = JobHud.Create();
        Blueprints.StartJob();
        Outfits.StartJob();
        SniperMission.Begin(SniperCatalog.Now);
    }

    public void OnSniperWon(int contract, int stars)
    {
        bool isFirst = SniperCatalog.Finish(contract, stars);
        JobStats.Stars = stars;
        gatheredCurrency += SniperCatalog.All[contract].Cash / (isFirst ? 1 : 3) + JobStats.Headshots * 5;
        Hud.Finish(stars);
        Preview.Report("sniper " + (contract + 1) + " won, stars " + stars + ", cash " + gatheredCurrency + ", shots " + JobStats.Shots + ", hits " + JobStats.Hits + ", kills " + JobStats.Kills + ", headshots " + JobStats.Headshots);
        Blueprints.EndJob(false);
        GameUiManager.Instance.OnGameWon(gatheredCurrency);
        DataManager.Instance.SaveGlobalData();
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
        playerScript.OnFollowPath(allLevelPhases[currentPhaseIndex].PhaseMovePath, playerMoveDurationOnPath, 1, allLevelPhases[currentPhaseIndex].LookAhead);
    }

    private void OnPlayerEndFollowPath()
    {
        playerScript.SetPace(1f);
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

    /// <summary>The first one of a job comes with a word of advice.</summary>
    public void OnThrown()
    {
        if (!hasWarned)
            Hud.ShowGoal("Shoot it out of the sky!");

        hasWarned = true;
    }

    /// <summary>Why it is over, in case that Jimmy does not survive this.</summary>
    public void LoseBy(string reason)
    {
        FailReason = reason;
    }

    public void FailJob(string reason)
    {
        if (GameOver)
            return;

        FailReason = reason;
        OnGameEnded(false);
    }

    // One of the fights has it, if it is time for one. Never two prizes in the same fight.
    private void HidePrize(ShootTarget.Kind kind, int number)
    {
        if (number == 0)
            return;

        for (int tries = 0; tries < 20; ++tries)
        {
            LevelPhaseScript phase = allLevelPhases[Random.Range(0, allLevelPhases.Length)];
            int cluster = Random.Range(0, phase.ClusterCount);
            ShootTarget.Kind other;

            if (phase.HasPrize(cluster, out other))
                continue;

            phase.PlacePrize(cluster, kind, number);
            return;
        }
    }

    /// <summary>
    /// Points for the blueprints and cash. A small "+20" goes up where Jimmy earned it, or the
    /// cash when he works on no blueprint.
    /// </summary>
    public void Reward(Vector3 where, int points, int cash)
    {
        Blueprints.Earn(points);
        gatheredCurrency += cash;

        if (Hud == null || GameOver)
            return;

        if (Blueprints.IsAnyCollecting)
            Hud.ShowGain(where, "+" + points);
        else if (cash > 0)
            Hud.ShowGain(where, "+$" + cash);
    }

    /// <summary>He lost a heart but stands. Everybody waits a moment to see if he falls.</summary>
    public void OnPlayerWounded()
    {
        Hud.Flash();
        Hud.ShowGoal("You're hit!\nOne more and it's over.");
        MMVibrationManager.Haptic(HapticTypes.HeavyImpact, true, false);

        foreach (EnemyScript enemy in FindObjectsOfType<EnemyScript>())
            enemy.Surprise();
    }

    /// <summary>Somebody had to jump out of the way.</summary>
    public void OnEnemyDodged(EnemyScript enemy)
    {
        Reward(enemy.transform.position + Vector3.up * aboveHead, Blueprints.ForDodge, 0);
    }

    public void OnTargetBroken(ShootTarget target)
    {
        if (target.Is == ShootTarget.Kind.Blueprint)
        {
            Blueprints.Find(target.Points);
            Hud.ShowGoal("Blueprint found:\n" + Arsenal.All[target.Points].Name + "!");
            return;
        }

        if (target.Is == ShootTarget.Kind.Suitcase)
        {
            Outfits.Find(target.Points);
            Hud.ShowGoal("New outfit:\n" + Outfits.All[target.Points].Name + "!");
            return;
        }

        if (target.Is == ShootTarget.Kind.Pigeon)
        {
            gatheredCurrency += MoneyPigeon.Cash;
            Hud.ShowGoal("$" + MoneyPigeon.Cash + " from above!\nThe bird is fine.");
            return;
        }

        Reward(target.transform.position + Vector3.up, target.Points, target.Is == ShootTarget.Kind.Crate ? 15 : 5);

        if (target.Is != ShootTarget.Kind.Crate)
            return;

        ++stashSmashed;
        Hud.ShowStash(stashSmashed, stashCount);

        if (IsClusterClean())
            GoOn();
    }

    // Everybody is down, off to the next step.
    private void GoOn()
    {
        playerScript.SetPace(allLevelPhases[currentPhaseIndex].RunPace);
        OnPlayerSlowMo(true, 1f, 2f);
    }

    // Between two phases there is no cluster, but a last bullet can still be in the air.
    private bool IsClusterClean()
    {
        return currentClusterIndex >= 0 && currentPhaseIndex < allLevelPhases.Length && allLevelPhases[currentPhaseIndex].CheckIfClusterIsClean(currentClusterIndex);
    }

    public void ThrowConfetti()
    {
        Instantiate(winParticleObj, playerScript.transform.position + Vector3.up * 5f, Quaternion.identity);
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
            ThrowConfetti();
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
        Preview.Report((SniperCatalog.Now >= 0 ? "sniper " + (SniperCatalog.Now + 1) : "job " + (JobIndex + 1)) + " lost, dodges " + dodges + ", kills " + JobStats.Kills + ", " + FailReason);
        Hud.Finish(0);
        Blueprints.EndJob(false);

        // Up on the roof there was no time for a drink.
        if (SniperCatalog.Now < 0)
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
        Preview.Report("job " + (JobIndex + 1) + " won, dodges " + dodges + ", stars " + JobStats.Stars + ", cash " + gatheredCurrency + ", shots " + JobStats.Shots
            + ", points " + Blueprints.Earned + ", blueprint " + Blueprints.FoundNow + ", hits " + JobStats.Hits + ", kills " + JobStats.Kills + ", headshots " + JobStats.Headshots);
        data.CurrentGlobalData.Drink = Drinks.None;
        data.FinishJob(JobIndex, JobStats.Stars);
        Blueprints.EndJob(true);
        Outfits.EndJob();

        if (JobStats.FirstTime)
            Comic.Prepare(StoryCatalog.ComicAfter(JobIndex));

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

        // A quiet moment before every fight: the gun is ready.
        coolsFor = 0f;

        if (IsClusterClean())
        {
            GoOn();
        }
        else
        {
            playerScript.SetPace(allLevelPhases[currentPhaseIndex].FightPace(currentClusterIndex));
            OnPlayerSlowMo(true, fightTime, 2.5f);
        }

        allLevelPhases[currentPhaseIndex].OnEnemiesHostile(currentClusterIndex);
        CallBackup();

        if (++fights == pigeonAt)
            MoneyPigeon.Release();

        if (allLevelPhases[currentPhaseIndex].CarIsComing)
            Hud.ShowGoal("Watch out, a car!");

        ShootTarget.Kind prize;

        if (allLevelPhases[currentPhaseIndex].HasPrize(currentClusterIndex, out prize))
            Hud.ShowGoal(prize == ShootTarget.Kind.Blueprint ? "A blueprint! Shoot it!" : "Somebody's suitcase! Shoot it!");
    }

    private void CallBackup()
    {
        if (currentClusterIndex >= 0 && currentPhaseIndex < allLevelPhases.Length && allLevelPhases[currentPhaseIndex].CallBackup(currentClusterIndex))
            Hud.ShowGoal(allLevelPhases[currentPhaseIndex].CarIsComing ? "Watch out, a car!" : "Here come more of them!");
    }

    public void OnEnemyKill(EnemyScript enemy)
    {
        if (!GameOver)
        {
            if (IsClusterClean())
                GoOn();
            else
                CallBackup();
        }

        Reward(enemy.transform.position + Vector3.up * aboveHead, enemy.Points + (enemy.HitInTheHead ? Blueprints.ForHeadshot : 0), enemy.IsBoss ? 60 : 10);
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

    public PlayerScript RequestPlayerScript()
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
