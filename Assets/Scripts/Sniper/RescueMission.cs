using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Somebody is tied up. Jimmy shoots the rope, and then everybody who gets in the way while his
/// friend runs from one hiding place to the next, to the car that waits at the end.
/// </summary>
public class RescueMission : SniperMission
{
    private const float runs = 5.2f, chases = 1.4f, comes = 6.5f; // metres a second
    private const float catches = 1.3f, headroom = 3.75f, edge = 12.8f, besideCrates = 1.7f;
    private const float nextOne = 3.2f; // seconds that everybody waits longer than the one before him

    private class Guard
    {
        public SniperActor Man;
        public ShotClock Clock;
        public bool Chases, IsInIron, IsThere;
        public float Left, Speed = chases;

        public bool IsUp { get { return Man != null && Man.IsAlive; } }
    }

    private class Stage
    {
        public Vector3 At;
        public string[] Men;
    }

    private readonly List<Stage> stages = new List<Stage>();
    private readonly List<Guard> guards = new List<Guard>();
    private readonly List<Vector3> threats = new List<Vector3>();
    private SniperActor friend;
    private ShootTarget rope;
    private Transform car;
    private int stage, lastWithMen;
    private bool isAlarmed, isHiding, isFree, hasAskedForRope;

    protected override string Hint { get { return "Shoot the rope,\nand whoever stops " + contract.Whom + "!"; } }

    protected override void Prepare()
    {
        foreach (string plan in contract.Stages)
        {
            string[] half = plan.Split(':');
            stages.Add(new Stage { At = SniperPlace.At(half[0].Trim().Split(' '), 0), Men = half[1].Trim().Length == 0 ? new string[0] : half[1].Split(';') });

            if (stages[stages.Count - 1].Men.Length > 0)
                lastWithMen = stages.Count - 1;
        }

        Vector3 stands;
        rope = place.Post(stages[0].At, out stands);
        friend = place.Person(false, stands, contract.Friend);

        for (int i = 1; i < stages.Count - 1; ++i)
            place.Cover(stages[i].At + Vector3.right * besideCrates);

        foreach (Stage one in stages)
        {
            foreach (string man in one.Men)
            {
                string[] word = man.Trim().Split(' ');

                if (word[0] == "T")
                    place.Shed(SniperPlace.At(word, 1), SniperPlace.Number(word[3]));
            }
        }

        Vector3 end = stages[stages.Count - 1].At;
        car = place.Car(end.x + Mathf.Sign(end.x) * 2.6f, end.x > 0f);
        Send(stages[0].Men, true);
    }

    protected override void OnReady()
    {
        friend.Stand(false, stages[0].At + Vector3.back * 40f);
    }

    private void Send(string[] men, bool areThere)
    {
        for (int i = 0; i < men.Length; ++i)
        {
            string[] word = men[i].Trim().Split(' ');
            Vector3 at = SniperPlace.At(word, 1), from = at;
            bool isOnRoof = word[0] == "T", chasing = word[0] == "R";

            if (isOnRoof)
                from.y = SniperPlace.Number(word[3]);
            else if (!areThere && !chasing)
                from.x = Mathf.Sign(at.x) * edge;

            Guard guard = new Guard { Man = place.Person(true, from), Chases = chasing, IsInIron = word[0] == "V", Left = contract.Patience + i * nextOne };
            ((EnemyScript)guard.Man.Human).Toughen(1);

            if (guard.IsInIron)
                EnemyLook.Wear(guard.Man.transform, "iron_vest", EnemyLook.Chest);

            guards.Add(guard);

            if (areThere)
                StartCoroutine(StandCo(guard));
            else if (isOnRoof)
                StartCoroutine(PopUpCo(guard, from));
            else if (!chasing)
                guard.Man.Go(at, comes, () => Aim(guard));
        }
    }

    // His animator needs a frame.
    private IEnumerator StandCo(Guard guard)
    {
        yield return null;
        guard.IsThere = true;

        if (guard.IsUp)
            guard.Man.Stand(false, friend.transform.localPosition);
    }

    private IEnumerator PopUpCo(Guard guard, Vector3 at)
    {
        const float below = 2.9f, time = 0.7f;

        for (float t = 0f; t < 1f && guard.IsUp; t += Time.deltaTime / time)
        {
            guard.Man.transform.localPosition = at + Vector3.down * below * (1f - t) * (1f - t);
            yield return null;
        }

        if (!guard.IsUp)
            yield break;

        guard.Man.transform.localPosition = at;
        Aim(guard);
    }

    private void Aim(Guard guard)
    {
        guard.IsThere = true;
        guard.Man.Stand(true, friend.transform.localPosition);
    }

    private void Update()
    {
        if (IsOver || GameManager.GameOver)
            StopClocks();

        if (!rifle.IsReady || IsOver || GameManager.GameOver)
            return;

        if (!isFree && rope.IsBroken)
        {
            isFree = true;
            Hud.ShowGoal("The rope is gone!");
        }

        if (!friend.IsAlive)
        {
            Lose("They got " + contract.Whom + "!");
            return;
        }

        bool isClear = true;
        threats.Clear();

        foreach (Guard guard in guards)
        {
            if (guard.IsUp)
            {
                isClear = false;
                Threaten(guard);
            }
            else if (guard.Clock != null)
            {
                Destroy(guard.Clock.gameObject);
                guard.Clock = null;
            }
        }

        if (rifle.IsBusy)
            threats.Clear();

        rifle.Hud.ShowArrows(threats, rifle.View, rifle.Zoom);

        if (!isClear || IsOver)
            return;

        if (!isFree)
        {
            if (!hasAskedForRope)
                Hud.ShowGoal("Now the rope!");

            hasAskedForRope = true;
        }
        else if (stage == 0 || isHiding)
        {
            GoOn();
        }
    }

    private void StopClocks()
    {
        foreach (Guard guard in guards)
        {
            if (guard.Clock != null)
                Destroy(guard.Clock.gameObject);

            guard.Clock = null;
        }
    }

    // The next men come while he still runs.
    private void GoOn()
    {
        isHiding = false;
        guards.Clear();
        ++stage;
        bool isEnd = stage == stages.Count - 1;
        friend.Go(isEnd ? car.localPosition : stages[stage].At, runs, isEnd ? (System.Action)Win : Hide);
        Send(stages[stage].Men, false);
        Hud.ShowGoal(isEnd ? "To the car!" : stage == 1 ? "Run! Cover the way!" : "Here come more of them!");
    }

    private void Hide()
    {
        isHiding = true;
        friend.Cower();

        foreach (Guard guard in guards)
        {
            if (guard.Chases && guard.IsUp)
            {
                float way = Vector3.Distance(guard.Man.transform.localPosition, friend.transform.localPosition);
                guard.Speed = Mathf.Max(chases, way / guard.Left);
                guard.Man.Chase(friend.transform, guard.Speed);
                guard.IsThere = true;
            }
        }
    }

    private void Threaten(Guard guard)
    {
        bool counts = isAlarmed && guard.IsThere && (stage == 0 || isHiding);

        if (!counts || rifle.IsBusy)
        {
            if (guard.Clock != null)
                guard.Clock.transform.localScale = Vector3.zero;

            return;
        }

        Vector3 there = guard.Man.transform.position;

        if (guard.Chases)
            guard.Left = Mathf.Max(0f, Vector3.Distance(there, friend.transform.position) - catches) / guard.Speed;
        else
            guard.Left -= Mathf.Min(Time.deltaTime, 0.1f);

        if (guard.Clock == null)
            guard.Clock = Hud.AddClock();

        guard.Clock.Show(there + Vector3.up * headroom, guard.Left, false);
        threats.Add(there + Vector3.up * 1.6f);

        if (guard.Left > 0f)
            return;

        SoundManager.Instance.PlaySound(SoundManager.SoundType.PistolSound);
        Jimmy.Splash(friend.transform.position + Vector3.up * 1.7f);
        Lose("They got " + contract.Whom + "!");
        friend.Human.OnDeath();
    }

    public override bool Counts(RaycastHit hit)
    {
        HumanBodyPartScript part = hit.collider.GetComponent<HumanBodyPartScript>();

        if (part == null || part.isEnemyHead)
            return true;

        foreach (Guard guard in guards)
        {
            if (guard.IsInIron && guard.IsUp && Owns(guard.Man.Human, hit))
                return false;
        }

        return true;
    }

    public override void OnBounced()
    {
        Hud.ShowGoal("CLANK! He wears iron.\nAim for the head!");
    }

    public override bool IsLast(RaycastHit hit)
    {
        int up = 0;

        foreach (Guard guard in guards)
            up += guard.IsUp ? 1 : 0;

        return stage == lastWithMen && up == 1;
    }

    // They all hear it. The first ones only stood around until then.
    public override void OnShot(bool wasGood)
    {
        if (isAlarmed)
            return;

        isAlarmed = true;

        foreach (Guard guard in guards)
        {
            if (guard.IsUp)
                guard.Man.Stand(true, friend.transform.localPosition);
        }
    }

    // He drives off.
    protected override IEnumerator FarewellCo()
    {
        const float lasts = 2.2f;
        friend.gameObject.SetActive(false);
        Hud.ShowGoal("Safe!");
        Transform eye = rifle.View.transform;
        Vector3 from = eye.position + (car.position - eye.position) * 0.62f, start = car.localPosition;
        float away = Mathf.Sign(start.x);

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / lasts)
        {
            car.localPosition = start + Vector3.right * away * t * t * 22f;
            eye.position = from;
            eye.rotation = Quaternion.LookRotation(car.position + Vector3.up - from);
            rifle.View.fieldOfView = 50f;
            yield return null;
        }
    }

    public override bool FindTarget(out Vector3 target)
    {
        target = Vector3.zero;
        float soonest = float.MaxValue;

        foreach (Guard guard in guards)
        {
            if (!guard.IsUp || guard.Left >= soonest)
                continue;

            soonest = guard.Left;
            target = HeadOf(guard.Man);
        }

        if (soonest < float.MaxValue)
            return true;

        target = rope.GetComponent<Collider>().bounds.center;
        return !rope.IsBroken;
    }
}
