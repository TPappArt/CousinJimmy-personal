using System.Collections;
using UnityEngine;

public class EnemyScript : HumanScript
{
    [Header("Enemy Specific Props")]
    public bool IsHostile = false;
    [SerializeField] private GameObject enemySkin;
    [SerializeField] private GameObject angerParticle;

    private const float nextShot = 3.2f, surprise = 1.6f;
    private const float stagger = 0.5f, afterRun = 0.6f;        // seconds that a hit gives Jimmy
    private const float runSpeed = 6.5f, turnTime = 0.18f, runLean = 9f;

    /// <summary>Real seconds between seeing Jimmy and shooting him.</summary>
    [HideInInspector] public float Patience = 5f;

    public bool IsBoss { get; private set; }
    public bool IsMarked { get; private set; }
    public bool IsThrower { get; private set; }

    /// <summary>He only comes when all others of his fight are down.</summary>
    public bool IsBackup { get; private set; }

    /// <summary>How many shots of the pistol he takes. 0 until somebody decides.</summary>
    public int Toughness { get; private set; }

    /// <summary>Seconds until he shoots, or until the marked man is gone.</summary>
    public float SecondsLeft { get { return untilShot; } }

    /// <summary>Where he stands, also while he still hides.</summary>
    public Vector3 StandsAt { get { return isHidden ? transform.parent.TransformPoint(standingAt) : transform.position; } }

    /// <summary>What he is worth for the blueprints.</summary>
    public int Points { get { return IsBoss ? 100 : 10 * Toughness; } }

    private int health = 1, fullHealth = 1;
    private bool dodges, isRunning, isReacting;
    private float untilShot;
    private float firstShot;
    private Transform hearts;
    private string bossName;
    private GameObject mark;
    private bool isHidden;
    private Vector3 standingAt;

    private const float clockHeight = 3.75f, windUp = 0.7f, nextThrow = 4.4f;
    private ShotClock clock;
    private string throws;
    private GameObject inHand;
    private Transform arm;
    private float throwing;

    private const int armourFrom = 4;       // bosses who take fewer shots have none
    private BossArmour armour;
    private bool hadArmour;
    private ShootTarget shield;

    /// <summary>Only the bullseye helps now.</summary>
    public bool IsArmoured { get { return armour != null; } }

    /// <summary>He hides behind a door: shoot his head, or the door first.</summary>
    public bool HasShield { get { return shield != null && !shield.IsBroken; } }

    private Transform playerBodyPartToShoot;
    private bool lookAtPlayer;
    private Vector3 lookPos;

    /// <summary>Waits out of sight, and runs to his place when it is his turn.</summary>
    public EnemyScript ComeFrom(Vector3 place, bool isBackup)
    {
        isHidden = true;
        IsBackup = isBackup;
        standingAt = transform.localPosition;
        transform.localPosition = place;
        return this;
    }

    /// <summary>The marked man does not shoot. He gets away when he is not hit in time.</summary>
    public EnemyScript Mark()
    {
        IsMarked = true;
        Toughen(1);
        Patience += 1f;
        mark = ModelLibrary.Prop("target_mark", transform);
        mark.transform.localPosition = Vector3.up * 2.95f;
        mark.transform.localScale = Vector3.one * 1.3f;
        return this;
    }

    public EnemyScript MakeBoss(int strength, string title)
    {
        IsBoss = true;
        Toughness = health = fullHealth = strength;
        dodges = true;
        bossName = title;
        Patience += 1.5f;
        transform.localScale *= 1.4f;
        return this;
    }

    /// <summary>
    /// 1 falls at the first shot, 2 wears a bowler hat and 3 an iron vest. A dodger, with his
    /// red headband, runs to another spot whenever he is hit. The first decision counts.
    /// </summary>
    public EnemyScript Toughen(int shots, bool isDodger = false)
    {
        if (Toughness > 0)
            return this;

        Toughness = health = fullHealth = shots;
        dodges = isDodger;

        if (isDodger)
            EnemyLook.Wear(transform, "headband", EnemyLook.Head);
        else if (shots == 2)
            EnemyLook.Wear(transform, "hat_bowler", EnemyLook.Head);
        else if (shots >= 3)
        {
            EnemyLook.Wear(transform, "hat_steel", EnemyLook.Head);
            EnemyLook.Wear(transform, "iron_vest", EnemyLook.Chest);
        }

        return this;
    }

    public EnemyScript GiveShield()
    {
        const int planks = 3; // shots
        Toughen(1);
        GameObject door = ModelLibrary.Prop("shield", transform);
        door.transform.localPosition = new Vector3(0f, 0.1f, 0.75f);
        door.transform.localScale = Vector3.one * 1.12f;
        shield = ShootTarget.Create(door, Blueprints.ForDodge, ShootTarget.Kind.Shield);
        shield.Strength = planks;
        return this;
    }

    private void DropShield()
    {
        if (!HasShield)
            return;

        shield.GetComponent<Collider>().enabled = false;
        shield.transform.SetParent(transform.parent, true);
        shield.gameObject.AddComponent<Rigidbody>().velocity = new Vector3(Random.Range(-2f, 2f), 3f, 0f);
        Destroy(shield.gameObject, 2f);
    }

    /// <summary>Jimmy dodged a bullet, and nobody expected that.</summary>
    public void Surprise()
    {
        untilShot += surprise;
    }

    /// <summary>Seconds until he shoots, counted from when he is in his place.</summary>
    public void SetClock(float seconds)
    {
        firstShot = seconds;
    }

    /// <summary>He throws things that have to be shot out of the sky.</summary>
    public EnemyScript MakeThrower(bool withMolotovs)
    {
        IsThrower = true;
        throws = withMolotovs ? "molotov" : "grenade";
        arm = ModelLibrary.FindDeep(transform, "mixamorig:LeftArm");
        inHand = ModelLibrary.Prop(throws, ModelLibrary.FindDeep(transform, "mixamorig:LeftHand"));
        inHand.transform.localScale = Vector3.one * 1.5f;
        return this;
    }

    // The clock over him shows how long he still needs.
    private void ShowClock()
    {
        if (clock == null)
            clock = GameManager.Instance.Hud.AddClock();

        clock.Show(transform.position + Vector3.up * clockHeight * (IsBoss ? 1.33f : 1f), untilShot, IsMarked);
    }

    private void Throw()
    {
        throwing = 1f;
        inHand.SetActive(false);
        Thrown.Throw(inHand.transform.position, throws);
        GameManager.Instance.OnThrown();
    }

    // There is no animation for it: his arm goes up and comes down.
    private void LateUpdate()
    {
        if (inHand == null || arm == null || IsDead)
            return;

        bool aims = lookAtPlayer && !isRunning && untilShot < windUp;
        float up = throwing > 0f ? throwing : aims ? 1f - untilShot / windUp : 0f;
        throwing = Mathf.Max(0f, throwing - Time.unscaledDeltaTime * 2.5f);

        if (up > 0f)
            arm.rotation = Quaternion.AngleAxis(-150f * Mathf.SmoothStep(0f, 1f, up), transform.right) * arm.rotation;

        if (!inHand.activeSelf && untilShot < windUp * 1.5f)
            inHand.SetActive(true);
    }

    // At half of his strength a boss puts on armour, however hard the last hit was.
    private void PutOnArmour()
    {
        const float firstThrow = 2.4f; // seconds
        hadArmour = true;
        health = (fullHealth + 1) / 2;
        GameManager.Instance.Hud.ShowBoss(bossName, health, fullHealth);
        armour = BossArmour.Create(this, fullHealth < 7 ? 2 : 3);
        MakeThrower(false);
        untilShot = firstThrow;
        RunAway();
    }

    /// <summary>He needs a moment to get over it.</summary>
    public void OnArmourGone()
    {
        const float shocked = 3.2f; // seconds
        armour = null;
        IsThrower = false;
        Destroy(inHand);
        inHand = null;
        untilShot = Mathf.Max(untilShot, shocked + GameManager.Instance.ExtraPatience * 0.5f);
        GameManager.Instance.Hud.ShowBoss(bossName, health, fullHealth);
    }

    public void RunAway()
    {
        if (!isReacting)
            StartCoroutine(DodgeCo());
    }

    public override bool TakeHit(int damage)
    {
        if (armour != null)
        {
            armour.Clank();
            return false;
        }

        health -= damage;

        if (IsBoss && !hadArmour && fullHealth >= armourFrom && health <= fullHealth / 2)
        {
            PutOnArmour();
            return false;
        }

        if (IsBoss)
            GameManager.Instance.Hud.ShowBoss(bossName, health, fullHealth);

        ShowHearts();

        if (health <= 0)
        {
            DropShield();
            return true;
        }

        untilShot += stagger;

        if (dodges && !isReacting)
            StartCoroutine(DodgeCo());

        return false;
    }

    // One heart for every shot that he still takes. Bosses have a bar on the screen instead.
    private void ShowHearts()
    {
        if (hearts != null)
            Destroy(hearts.gameObject);

        if (IsBoss || fullHealth < 2 || health <= 0)
            return;

        hearts = new GameObject("Hearts").transform;
        hearts.SetParent(transform, false);
        hearts.localPosition = Vector3.up * 3.1f;

        for (int i = 0; i < health; ++i)
        {
            GameObject heart = ModelLibrary.Prop("heart", hearts);
            heart.transform.localPosition = Vector3.right * (i - (health - 1) * 0.5f) * 0.46f;
        }
    }

    // The rest of a burst still hits him, and then he runs for another spot. The clock starts
    // again there, so a better gun means fewer runs and not less time.
    private IEnumerator DodgeCo()
    {
        isReacting = true;
        yield return new WaitForSecondsRealtime(Arsenal.Current.Burst * 0.1f + 0.08f);

        // Jimmy is not there any more after a lost job.
        if (GameManager.GameOver)
            yield break;

        yield return RunCo(FindSpot());
        isReacting = false;
        untilShot = Mathf.Max(untilShot, Patience * afterRun);
        GameManager.Instance.OnEnemyDodged();
    }

    // Turns to where he goes, runs there and turns back to Jimmy. All of it in real time: the
    // slow motion is only how Jimmy sees the rest.
    private IEnumerator RunCo(Vector3 to)
    {
        Vector3 from = transform.position, way = to - from;
        way.y = 0f;

        if (way.magnitude < 0.3f)
            yield break;

        isRunning = true;
        humanAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
        UpdateHumanState(2);

        Quaternion ahead = Quaternion.LookRotation(way) * Quaternion.Euler(runLean, 0f, 0f);
        float time = way.magnitude / runSpeed + turnTime;

        for (float t = 0f; t < time && !GameManager.GameOver; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f))
        {
            float part = t / time;
            transform.position = Vector3.Lerp(from, to, Mathf.Lerp(part, Mathf.SmoothStep(0f, 1f, part), 0.5f));
            float turned = Mathf.SmoothStep(0f, 1f, Mathf.Min(t, time - t) / turnTime);
            transform.rotation = Quaternion.Slerp(TowardsJimmy(), ahead, turned);
            yield return null;
        }

        transform.position = to;
        transform.rotation = TowardsJimmy();
        UpdateHumanState(1);
        isRunning = false;
        yield return new WaitForSecondsRealtime(turnTime);

        if (!isRunning)
            humanAnimator.updateMode = AnimatorUpdateMode.Normal;
    }

    private Quaternion TowardsJimmy()
    {
        lookPos = playerBodyPartToShoot.position - transform.position;
        lookPos.y = 0;
        return Quaternion.LookRotation(lookPos);
    }

    // Somewhere else on the step, in front of Jimmy, not on top of anybody and with nothing in
    // the way there.
    private Vector3 FindSpot()
    {
        Vector3 here = transform.localPosition, best = here;
        Vector3 player = transform.parent.InverseTransformPoint(GameManager.Instance.RequestPlayerScript().transform.position);
        float bestScore = 0f;

        for (int i = 0; i < 24; ++i)
        {
            Vector3 spot = here;
            spot.x = Random.Range(-3.8f, 3.8f);
            spot.z = Mathf.Clamp(standingAt.z + Random.Range(-1.5f, 1.5f), player.z + 6.5f, player.z + 15f);
            float far = Mathf.Abs(spot.x - here.x);
            float score = Mathf.Min(far, 3.5f) + Random.value;

            if (far < 2f || score <= bestScore || !IsFree(transform.parent.TransformPoint(spot)))
                continue;

            bestScore = score;
            best = spot;
        }

        return transform.parent.TransformPoint(best);
    }

    private bool IsFree(Vector3 spot)
    {
        if (Physics.CheckCapsule(spot + Vector3.up, spot + Vector3.up * 2f, 0.75f, -1, QueryTriggerInteraction.Ignore))
            return false;

        Vector3 here = transform.position, way = spot - here;

        foreach (RaycastHit hit in Physics.CapsuleCastAll(here + Vector3.up, here + Vector3.up * 2f, 0.4f, way.normalized, way.magnitude, -1, QueryTriggerInteraction.Ignore))
        {
            // People make room for each other, furniture does not.
            if (hit.collider.GetComponent<HumanBodyPartScript>() == null)
                return false;
        }

        return true;
    }

    private IEnumerator ComeInCo()
    {
        isReacting = true;
        yield return RunCo(StandsAt);
        isHidden = isReacting = false;
    }

    private void Start()
    {
        if (!isHidden)
            standingAt = transform.localPosition;

        playerBodyPartToShoot = GameManager.Instance.RequestPlayerScript().ReturnHumanBodyPart(8).transform;
    }

    private void Update()
    {
        if(IsHostile && !lookAtPlayer)
        {
            enemySkin.layer = LayerMask.NameToLayer("Enemy");
            UpdateHumanState(1);
            untilShot = IsThrower ? firstShot : firstShot + GameManager.Instance.ExtraPatience;
            ShowHearts();

            if (isHidden)
                StartCoroutine(ComeInCo());

            if (IsBoss)
                GameManager.Instance.Hud.ShowBoss(bossName, health, fullHealth);

            lookAtPlayer = true;
        }

        if (lookAtPlayer && !GameManager.GameOver)
            ShowClock();

        if (lookAtPlayer && !isRunning)
        {
            CountDown();
            transform.rotation = Quaternion.Slerp(transform.rotation, TowardsJimmy(), Time.deltaTime * 12f);
        }
    }

    private void CountDown()
    {
        if (GameManager.GameOver)
            return;

        // A browser tab that was away for a while comes back with one very long frame.
        untilShot -= Mathf.Min(Time.unscaledDeltaTime, 0.1f);

        if (untilShot > 0f)
            return;

        if (IsMarked)
        {
            GameManager.Instance.FailJob("The marked man got away!");
            return;
        }

        if (IsThrower)
        {
            Throw();
            untilShot = nextThrow;
            return;
        }

        // One burst is deadly, unless it hits a crate or an iron flask, or Jimmy dodges it.
        OnShoot(playerBodyPartToShoot);
        untilShot = nextShot;
    }

    private void OnDestroy()
    {
        if (hearts != null)
            Destroy(hearts.gameObject);

        if (angerParticle != null)
            angerParticle.SetActive(false);

        if (mark != null)
            Destroy(mark);

        if (clock != null)
            Destroy(clock.gameObject);

        if (inHand != null)
            Destroy(inHand);
    }

    //public void ShootAtTarget(Vector3 posTarget, Transform shootedTransform = null)
    //{
    //    var sec = DOTween.Sequence().SetUpdate(true);
    //    sec.Append(transform.DOLookAt(posTarget, 0.15f, AxisConstraint.Y));
    //    sec.AppendCallback(() => {

    //            OnShoot(posTarget, shootedTransform);
    //    });
    //}
}
