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

    // The second gun of a pair. The animations know nothing about it, so his left arm is lifted here,
    // and the gun always points where the other one does.
    private Transform rightGun, leftGun, rightHand, leftHand, leftArm, leftForeArm;
    private float armUp;

    /// <summary>Puts a second gun in his left hand, or takes it away with null.</summary>
    public void TakeSecondGun(Transform first, GameObject second)
    {
        if (leftGun != null)
            Destroy(leftGun.gameObject);

        rightGun = first;
        leftGun = second == null ? null : second.transform;

        if (leftGun == null)
            return;

        rightHand = first.parent;
        leftHand = ModelLibrary.FindDeep(transform, "mixamorig:LeftHand");
        leftArm = ModelLibrary.FindDeep(transform, "mixamorig:LeftArm");
        leftForeArm = ModelLibrary.FindDeep(transform, "mixamorig:LeftForeArm");
        leftGun.SetParent(leftHand, false);
        leftGun.localScale = first.localScale;
    }

    private void HoldSecondGun()
    {
        const float raise = 5f, outwards = -9f; // a second, degrees

        if (leftGun == null || IsDead)
            return;

        armUp = Mathf.MoveTowards(armUp, GameManager.Instance.IsFighting && !IsDodging ? 1f : 0f, Time.unscaledDeltaTime * raise);

        if (armUp > 0f)
        {
            Vector3 way = torsoRotated ? posForTorsoToLook - leftArm.position : transform.forward;
            way = Quaternion.AngleAxis(outwards, Vector3.up) * way;
            Point(leftArm, leftForeArm, way);
            Point(leftForeArm, leftHand, way);
        }

        leftGun.rotation = rightGun.rotation;
        Vector3 grip = transform.InverseTransformVector(rightGun.position - rightHand.position);
        leftGun.position = leftHand.position + transform.TransformVector(new Vector3(-grip.x, grip.y, grip.z));
    }

    private void Point(Transform bone, Transform next, Vector3 way)
    {
        Quaternion turn = Quaternion.FromToRotation(next.position - bone.position, way);
        bone.rotation = Quaternion.Slerp(Quaternion.identity, turn, armUp) * bone.rotation;
    }

    // The left gun takes the next man that nothing stands in front of, or else the same one.
    private Vector3 SecondTarget(Vector3 from, Vector3 first, Collider aimed)
    {
        const float widest = 40f, farthest = 17f, chest = 1.5f; // degrees, metres
        HumanBodyPartScript part = aimed == null ? null : aimed.GetComponent<HumanBodyPartScript>();
        Vector3 best = first;
        float bestAngle = widest;

        // A bullseye or a grenade needs both.
        if (part == null)
            return first;

        foreach (EnemyScript enemy in FindObjectsOfType<EnemyScript>())
        {
            Vector3 at = enemy.transform.position + Vector3.up * chest;
            float angle = Vector3.Angle(first - from, at - from);
            RaycastHit hit;

            if (enemy == part.HumanParentScript || !enemy.IsHostile || enemy.IsDead || enemy.IsArmoured || enemy.HasShield || angle >= bestAngle || Vector3.Distance(from, at) > farthest)
                continue;

            if (!Physics.SphereCast(from, 0.2f, at - from, out hit, farthest + 3f, -1, QueryTriggerInteraction.Ignore))
                continue;

            HumanBodyPartScript inTheWay = hit.collider.GetComponent<HumanBodyPartScript>();

            if (inTheWay == null || inTheWay.HumanParentScript != enemy)
                continue;

            bestAngle = angle;
            best = hit.point;
        }

        return best;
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

    /// <summary>The iron flask takes one bullet, and the rest of that burst.</summary>
    public override bool TakeHit(int damage)
    {
        if (IsSafe)
            return false;

        if (flaskUsed || !Drinks.Has(Drinks.IronFlask))
            return true;

        flaskUsed = true;
        safeUntil = Time.unscaledTime + 1f;
        GameManager.Instance.Hud.ShowGoal("The flask took it!");
        return false;
    }

    private IEnumerator Fire(Arsenal.Gun gun, Vector3 target, bool isLeft, bool isForFriend)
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
                bullet.Load(gun, !isForFriend && pellet == 0);
                bullet.OnMoveBullet(muzzle + direction * Vector3.Distance(target, muzzle), pellet == 0);
            }

            yield return new WaitForSecondsRealtime(0.1f);
        }
    }

    public void ShootAtTarget(Vector3 posTarget, Collider aimed)
    {
        posForTorsoToLook = posTarget;
        getTorsoRotation = true;

        HumanBodyPartScript part = aimed.GetComponent<HumanBodyPartScript>();
        bool isForFriend = part != null && part.HumanParentScript is FriendlyScript;
        StartCoroutine(Fire(Arsenal.Current, posTarget, false, isForFriend));

        if (Arsenal.Current.Twin)
            StartCoroutine(Fire(Arsenal.Current, SecondTarget(bulletSpawnTransfrom.position, posTarget, aimed), true, isForFriend));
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
