using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PlayerScript : HumanScript
{
    [Header("Player Specific Props")]
    [SerializeField] private Transform torsoToRotate;

    private bool torsoRotated = false;
    private bool getTorsoRotation = false;
    private Vector3 posForTorsoToLook;
    private Quaternion torsoRotation;

    private void LateUpdate()
    {
        TurnTorso();
        HoldSecondGun();
    }

    private void TurnTorso()
    {
        if (getTorsoRotation)
        {
            torsoToRotate.LookAt(posForTorsoToLook);
            torsoRotation = torsoToRotate.localRotation;
            getTorsoRotation = false;
            torsoRotated = true;
        }

        if (torsoRotated)
        {
            torsoToRotate.localRotation = torsoRotation;
        }

        // His legs point where he runs, and he ducks a little.
        if (turnAside != 0f)
            hips.rotation = transform.rotation * Quaternion.Euler(dodgeLean * Mathf.Abs(turnAside), dodgeTurn * turnAside, 0f) * Quaternion.Inverse(transform.rotation) * hips.rotation;
    }

    // The second gun of a pair. The animations know nothing about it. His left hand holds it as
    // the right one holds the first, only mirrored, and in a fight his left arm is lifted here.
    private Transform rightGun, leftGun, leftHand, leftArm, leftForeArm;
    private readonly List<KeyValuePair<Transform, Transform>> fingers = new List<KeyValuePair<Transform, Transform>>(); // right, left
    private float armUp;

    /// <summary>Puts a second gun in his left hand, or takes it away with null.</summary>
    public void TakeSecondGun(Transform first, GameObject second)
    {
        const string bone = "mixamorig:";

        if (leftGun != null)
            Destroy(leftGun.gameObject);

        rightGun = first;
        leftGun = second == null ? null : second.transform;

        if (leftGun == null)
            return;

        Transform rightHand = ModelLibrary.FindDeep(transform, bone + "RightHand");
        leftHand = ModelLibrary.FindDeep(transform, bone + "LeftHand");
        leftArm = ModelLibrary.FindDeep(transform, bone + "LeftArm");
        leftForeArm = ModelLibrary.FindDeep(transform, bone + "LeftForeArm");
        fingers.Clear();

        foreach (Transform finger in rightHand.GetComponentsInChildren<Transform>())
        {
            Transform other = finger.name.StartsWith(bone + "RightHand") && finger != rightHand ? ModelLibrary.FindDeep(leftHand, finger.name.Replace("Right", "Left")) : null;

            if (other != null)
                fingers.Add(new KeyValuePair<Transform, Transform>(finger, other));
        }

        leftGun.name = SecondGun;
        leftGun.SetParent(leftHand, false);
        Vector3 grip = rightHand.InverseTransformPoint(first.position);
        leftGun.localPosition = new Vector3(-grip.x, grip.y, grip.z);
        leftGun.localRotation = Mirror(Quaternion.Inverse(rightHand.rotation) * first.rotation);
        leftGun.localScale = Vector3.one * (first.lossyScale.x / leftHand.lossyScale.x);
    }

    public const string SecondGun = "Second gun";

    // The bones of his left side are those of the right side in a mirror, along x.
    private static Quaternion Mirror(Quaternion turn)
    {
        return new Quaternion(turn.x, -turn.y, -turn.z, turn.w);
    }

    private void HoldSecondGun()
    {
        const float raise = 5f, outwards = -4f; // a second, degrees

        if (leftGun == null || IsDead)
            return;

        foreach (KeyValuePair<Transform, Transform> finger in fingers)
            finger.Value.localRotation = Mirror(finger.Key.localRotation);

        armUp = Mathf.MoveTowards(armUp, GameManager.Instance.IsFighting && !IsDodging ? 1f : 0f, Time.unscaledDeltaTime * raise);

        if (armUp <= 0f)
            return;

        Vector3 way = torsoRotated ? posForTorsoToLook - leftArm.position : transform.forward;
        way = Quaternion.AngleAxis(outwards, Vector3.up) * way.normalized;

        // A pistol at the end of a straight arm, a long gun from the hip.
        bool isLong = Arsenal.Current.Hold == 1;
        Point(leftArm, leftForeArm, isLong ? way * 0.5f - transform.up * 0.75f - transform.right * 0.4f : way);
        Point(leftForeArm, leftHand, way);

        // Both barrels point the same way.
        leftHand.rotation = Quaternion.Slerp(leftHand.rotation, rightGun.rotation * Quaternion.Inverse(leftGun.localRotation), armUp);
    }

    private void Point(Transform bone, Transform next, Vector3 way)
    {
        Quaternion turn = Quaternion.FromToRotation(next.position - bone.position, way);
        bone.rotation = Quaternion.Slerp(Quaternion.identity, turn, armUp) * bone.rotation;
    }

    private const float dodgeSafe = 1f;         // seconds that nothing hits him, at least
    private const float afterBullet = 0.3f;     // seconds that he stays away after the last bullet
    private const float dodgeStep = 2.1f, shortStep = 0.8f; // metres
    private const float outTime = 0.28f, shortestAway = 0.3f, backTime = 0.36f;
    private const float dodgeTurn = 62f, dodgeLean = 16f;   // degrees

    private Transform hips;
    private float turnAside, dodgeSide = 1f, alarmUntil = -100f;
    private readonly List<float> threats = new List<float>(); // when something will hit him

    public bool IsDodging { get; private set; }

    public bool IsSafe { get { return Time.unscaledTime < safeUntil; } }

    /// <summary>He can save himself once in a job.</summary>
    public bool CanDodge { get; private set; } = true;

    /// <summary>The screen turns red: a bullet or a grenade is about to hit him.</summary>
    public bool IsInDanger { get { return !IsSafe && (ThreatIn < float.MaxValue || Time.unscaledTime < alarmUntil); } }

    /// <summary>Something is about to land that he cannot dodge.</summary>
    public void Alarm(float seconds)
    {
        alarmUntil = Time.unscaledTime + seconds;
    }

    /// <summary>A bullet is on its way to him.</summary>
    public void Threaten(float seconds)
    {
        threats.Add(Time.unscaledTime + seconds);
    }

    /// <summary>Seconds until the next thing hits him, or a very long time.</summary>
    public float ThreatIn
    {
        get
        {
            float next = float.MaxValue;
            threats.RemoveAll(at => at < Time.unscaledTime);

            foreach (float at in threats)
                next = Mathf.Min(next, at - Time.unscaledTime);

            return next;
        }
    }

    /// <summary>The last resort: a quick run to the side and back, while the bullet flies past.</summary>
    public bool Dodge()
    {
        if (IsDead || IsDodging || !CanDodge || ThreatIn == float.MaxValue)
            return false;

        CanDodge = false;
        float last = 0f;

        foreach (float at in threats)
            last = Mathf.Max(last, at - Time.unscaledTime);

        float away = Mathf.Max(shortestAway, last + afterBullet - outTime);
        safeUntil = Mathf.Max(safeUntil, Time.unscaledTime + Mathf.Max(dodgeSafe, last + afterBullet + backTime));
        StartCoroutine(DodgeCo(away));
        return true;
    }

    private IEnumerator DodgeCo(float awayTime)
    {
        IsDodging = true;
        torsoRotated = false;

        if (hips == null)
            hips = ModelLibrary.FindDeep(transform, "mixamorig:Hips");

        bool wasOnHisWay = moveSequence != null && moveSequence.IsActive();

        if (wasOnHisWay)
            moveSequence.Pause();

        // Another side every time, unless something is in the way there.
        dodgeSide = -dodgeSide;

        if (!IsFree(dodgeSide) && IsFree(-dodgeSide))
            dodgeSide = -dodgeSide;

        Vector3 home = transform.position, aside = transform.right * dodgeSide * (IsFree(dodgeSide) ? dodgeStep : shortStep);
        humanAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
        humanAnimator.speed = 1.25f;
        UpdateHumanState(2);

        float all = outTime + awayTime + backTime;

        for (float t = 0f; t < all && !IsDead; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f))
        {
            bool isBack = t > outTime + awayTime;
            float part = isBack ? 1f - (t - outTime - awayTime) / backTime : Mathf.Clamp01(t / outTime);
            transform.position = home + aside * Mathf.SmoothStep(0f, 1f, part);
            float wanted = isBack ? -dodgeSide * Mathf.Sin(part * Mathf.PI) : dodgeSide * Mathf.Sin(Mathf.Clamp01(t / (outTime + awayTime)) * Mathf.PI);
            turnAside = Mathf.MoveTowards(turnAside, wanted, Time.unscaledDeltaTime * 9f);
            yield return null;
        }

        turnAside = 0f;

        if (IsDead)
            yield break;

        transform.position = home;
        humanAnimator.updateMode = AnimatorUpdateMode.Normal;
        IsDodging = false;

        if (wasOnHisWay && moveSequence != null && moveSequence.IsActive())
        {
            UpdateHumanState(1);
            moveSequence.Play();
        }
        else
        {
            UpdateHumanState(0);
        }
    }

    private bool IsFree(float side)
    {
        foreach (RaycastHit hit in Physics.SphereCastAll(transform.position + Vector3.up * 1.2f, 0.4f, transform.right * side, dodgeStep, -1, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.GetComponentInParent<PlayerScript>() == null && hit.collider.GetComponent<HumanBodyPartScript>() == null)
                return false;
        }

        return true;
    }

    private const float paceChange = 2.5f; // a second
    private float pace = 1f, wantedPace = 1f;

    /// <summary>How quickly he goes along his path, on top of the slow motion.</summary>
    public void SetPace(float newPace)
    {
        wantedPace = newPace;
    }

    // His legs keep the same pace, so that he does not slide.
    private void Update()
    {
        if (IsDead || IsDodging)
            return;

        pace = Mathf.MoveTowards(pace, wantedPace, Mathf.Min(Time.unscaledDeltaTime, 0.1f) * paceChange);
        humanAnimator.speed = pace;

        if (moveSequence != null && moveSequence.IsActive())
            moveSequence.timeScale = pace;
    }

    private float safeUntil = -100f;
    private bool flaskUsed;

    public const int FullHearts = 2;

    /// <summary>Hits that he can take in one job. The last one is deadly.</summary>
    public int Hearts { get; private set; } = FullHearts;

    /// <summary>The iron flask takes one bullet, and the rest of that burst. After that it costs a heart.</summary>
    public override bool TakeHit(int damage)
    {
        const float afterHit = 1.5f; // seconds that nothing else hits him

        if (IsSafe)
            return false;

        if (!flaskUsed && Drinks.Has(Drinks.IronFlask))
        {
            flaskUsed = true;
            safeUntil = Time.unscaledTime + 1f;
            GameManager.Instance.Hud.ShowGoal("The flask took it!");
            return false;
        }

        --Hearts;
        GameManager.Instance.Hud.ShowHearts(Hearts);

        if (Hearts <= 0)
            return true;

        safeUntil = Time.unscaledTime + afterHit;
        GameManager.Instance.OnPlayerWounded();
        return false;
    }

    private IEnumerator Fire(Arsenal.Gun gun, Vector3 target, bool isLeft, BulletScript.Pull pull)
    {
        // Not quite at the same time.
        if (isLeft)
            yield return new WaitForSecondsRealtime(0.07f);

        for (int shot = 0; shot < gun.Burst && !IsDead; ++shot)
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.PistolSound);
            Vector3 muzzle = bulletSpawnTransfrom.position + bulletSpawnOffset;

            if (isLeft && leftGun != null)
                muzzle += leftGun.position - rightGun.position;

            for (int pellet = 0; pellet < gun.Pellets; ++pellet)
            {
                // The first bullet always goes where the crosshair is.
                Vector2 off = shot + pellet == 0 ? Vector2.zero : Random.insideUnitCircle * gun.Spread;
                Vector3 direction = Quaternion.LookRotation(target - muzzle) * Quaternion.Euler(off.y, off.x, 0f) * Vector3.forward;
                BulletScript bullet = Instantiate(bulletPrefabObj, muzzle, Quaternion.identity).GetComponent<BulletScript>();
                bullet.Load(gun, pull, shot + pellet == 0 && !isLeft, pellet == 0);
                bullet.OnMoveBullet(muzzle + direction * Vector3.Distance(target, muzzle), pellet == 0);
            }

            yield return new WaitForSecondsRealtime(0.1f);
        }
    }

    public void ShootAtTarget(Vector3 posTarget, Collider aimed, bool isAtHead)
    {
        posForTorsoToLook = posTarget;
        getTorsoRotation = true;

        HumanBodyPartScript part = aimed.GetComponent<HumanBodyPartScript>();
        HumanScript human = part == null ? null : part.HumanParentScript;
        BulletScript.Pull pull = new BulletScript.Pull { IsForFriend = human is FriendlyScript, HeadOf = isAtHead ? human : null };
        StartCoroutine(Fire(Arsenal.Current, posTarget, false, pull));

        if (Arsenal.Current.Twin)
            StartCoroutine(Fire(Arsenal.Current, posTarget, true, pull));
    }

    /// <summary>Red paint, for a hit without one of his usual bullets.</summary>
    public void Splash(Vector3 at)
    {
        Instantiate(bulletPrefabObj.GetComponent<BulletScript>().Blood, at, Quaternion.identity);
    }

    public override void OnHumanStopFollow()
    {
        torsoRotated = false;
        torsoToRotate.localRotation = Quaternion.Euler(90f, 0f, 0f);

        base.OnHumanStopFollow();
    }
}
