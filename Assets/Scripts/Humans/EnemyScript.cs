using System.Collections;
using UnityEngine;

public class EnemyScript : HumanScript
{
    [Header("Enemy Specific Props")]
    public bool IsHostile = false;
    [SerializeField] private GameObject enemySkin;
    [SerializeField] private GameObject angerParticle;

    private const float hiddenDepth = 2.4f, riseTime = 0.35f, nextShot = 2.4f;
    private const float stagger = 0.7f;        // seconds that a hit gives Jimmy
    private const float dodgeTime = 0.45f, waistHeight = 1.2f;

    /// <summary>Real seconds between seeing Jimmy and shooting him.</summary>
    [HideInInspector] public float Patience = 5f;

    public bool IsBoss { get; private set; }
    public bool IsMarked { get; private set; }

    /// <summary>How many shots of the pistol he takes. 0 until somebody decides.</summary>
    public int Toughness { get; private set; }

    /// <summary>Where he stands, also while he still hides.</summary>
    public Vector3 StandsAt { get { return isHidden ? transform.parent.TransformPoint(standingAt) : transform.position; } }

    /// <summary>What he is worth for the blueprints.</summary>
    public int Points { get { return IsBoss ? 100 : 10 * Toughness; } }

    private int health = 1, fullHealth = 1;
    private bool dodges, isDodging, isReacting;
    private float untilShot;
    private float roomPatience;
    private Transform hearts;
    private string bossName;
    private GameObject mark;
    private bool isHidden;
    private Vector3 standingAt;

    private Transform playerBodyPartToShoot;
    private bool lookAtPlayer;
    private Vector3 lookPos;
    private Quaternion lookRotation;

    /// <summary>Waits behind his cover until Jimmy is near, and then pops up.</summary>
    public EnemyScript Hide()
    {
        isHidden = true;
        standingAt = transform.localPosition;
        transform.localPosition = standingAt + Vector3.down * hiddenDepth;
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
    /// red headband, jumps to another spot whenever he is hit. The first decision counts.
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

    /// <summary>A room full of tough men needs more time.</summary>
    public void GiveTime(float seconds)
    {
        roomPatience = seconds;
    }

    public override bool TakeHit(int damage)
    {
        health -= damage;

        if (IsBoss)
            GameManager.Instance.Hud.ShowBoss(bossName, health, fullHealth);

        ShowHearts();

        if (health <= 0)
            return true;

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

    // The rest of a burst still hits him, and then he turns a cartwheel to another spot. The
    // clock starts again there, so a better gun means fewer jumps and not less time.
    private IEnumerator DodgeCo()
    {
        isReacting = true;
        yield return new WaitForSecondsRealtime(Arsenal.Current.Burst * 0.1f + 0.08f);

        // Jimmy is not there any more after a lost job.
        if (GameManager.GameOver)
            yield break;

        Vector3 from = transform.position, to = FindSpot();
        Quaternion facing = transform.rotation;
        Vector3 waist = Vector3.up * waistHeight * transform.localScale.y;
        float turn = Vector3.Dot(to - from, transform.right) > 0f ? -360f : 360f;
        isDodging = true;

        if (hearts != null)
            hearts.gameObject.SetActive(false);

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / dodgeTime)
        {
            float smooth = Mathf.SmoothStep(0f, 1f, t);
            Quaternion roll = Quaternion.AngleAxis(turn * smooth, facing * Vector3.forward);
            transform.rotation = roll * facing;
            transform.position = Vector3.Lerp(from, to, smooth) + Vector3.up * Mathf.Sin(Mathf.PI * t) * 0.6f + waist - roll * waist;
            yield return null;
        }

        transform.position = to;
        transform.rotation = facing;
        isDodging = isReacting = false;
        untilShot = Mathf.Max(untilShot, Patience);

        if (hearts != null)
            hearts.gameObject.SetActive(true);

        GameManager.Instance.OnEnemyDodged();
    }

    // Somewhere else in the room, in front of Jimmy and not on top of anybody.
    private Vector3 FindSpot()
    {
        Vector3 here = transform.position, best = here;
        Vector3 player = GameManager.Instance.RequestPlayerScript().transform.position;
        float bestScore = 0f;

        for (int i = 0; i < 24; ++i)
        {
            Vector3 spot = here;
            spot.x = transform.parent.position.x + Random.Range(-3.8f, 3.8f);
            spot.z = Mathf.Clamp(standingAt.z + transform.parent.position.z + Random.Range(-1.5f, 1.5f), player.z + 6.5f, player.z + 15f);
            float far = Mathf.Abs(spot.x - here.x);
            float score = Mathf.Min(far, 3.5f) + Random.value;

            if (far < 2f || score <= bestScore || Physics.CheckCapsule(spot + Vector3.up, spot + Vector3.up * 2f, 0.75f, -1, QueryTriggerInteraction.Ignore))
                continue;

            bestScore = score;
            best = spot;
        }

        return best;
    }

    private IEnumerator RiseCo()
    {
        Vector3 from = transform.localPosition;

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / riseTime)
        {
            transform.localPosition = Vector3.Lerp(from, standingAt, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }

        transform.localPosition = standingAt;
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
            angerParticle.SetActive(true);
            untilShot = Patience + roomPatience + GameManager.Instance.ExtraPatience;
            ShowHearts();

            if (isHidden)
                StartCoroutine(RiseCo());

            if (IsBoss)
                GameManager.Instance.Hud.ShowBoss(bossName, health, fullHealth);

            lookAtPlayer = true;
        }

        if (lookAtPlayer && !isDodging)
        {
            CountDown();
            lookPos = playerBodyPartToShoot.position - transform.position;
            lookPos.y = 0;
            lookRotation = Quaternion.LookRotation(lookPos);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 12f);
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

        // One burst is deadly, unless it hits a crate or an iron flask.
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
