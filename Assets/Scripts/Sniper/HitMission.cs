using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// One man among many, and a moment when nobody hears the shot: while the fireworks bang or the
/// bell rings, or when he gets out of his car. Too early, and he runs.
/// </summary>
public class HitMission : SniperMission
{
    private const float strolls = 1.9f, hurries = 3f, flees = 6f; // metres a second
    private static readonly Vector3 door = new Vector3(0f, 0f, 24.5f);

    private readonly List<SniperActor> doubles = new List<SniperActor>(), guests = new List<SniperActor>();
    private SniperActor man;
    private Coroutine walk;
    private float since;
    private bool isStarted, isSpotted, wasInTime = true, isLeaving, hasCome;
    private float nextRocket;

    protected override string Hint { get { return contract.Tell; } }

    protected override void Prepare()
    {
        man = Stroller(true, contract.Walk, contract.Look);

        foreach (string one in contract.Doubles)
        {
            string[] half = one.Split(':');
            doubles.Add(Stroller(true, half[1], half[0].Trim()));
        }

        foreach (string one in contract.Guests.Split('|'))
            guests.Add(Stroller(false, one, ""));

        if (contract.ComesAt > 0f)
            man.gameObject.SetActive(false);
    }

    private SniperActor Stroller(bool isEnemy, string way, string look)
    {
        SniperActor person = place.Person(isEnemy, SniperPlace.At(way.Trim().Split(' '), 0), look);

        if (isEnemy)
            ((EnemyScript)person.Human).Toughen(isEnemy && look == contract.Look ? 3 : 1);

        return person;
    }

    protected override void OnReady()
    {
        isStarted = true;

        if (contract.ComesAt > 0f)
            StartCoroutine(ArriveCo());
        else
            walk = StartCoroutine(WalkCo(man, contract.Walk, true));

        for (int i = 0; i < doubles.Count; ++i)
            StartCoroutine(WalkCo(doubles[i], contract.Doubles[i].Split(':')[1], true));

        string[] ways = contract.Guests.Split('|');

        for (int i = 0; i < guests.Count; ++i)
            StartCoroutine(WalkCo(guests[i], ways[i], true));
    }

    // From point to point, with a rest at every one. Nobody walks on after the alarm.
    private IEnumerator WalkCo(SniperActor person, string way, bool again)
    {
        string[] points = way.Trim().Split(';');

        do
        {
            foreach (string point in points)
            {
                string[] word = point.Trim().Split(' ');
                Vector3 to = SniperPlace.At(word, 0);

                if (points.Length > 1)
                {
                    bool isThere = false;
                    person.Go(to, again ? strolls : hurries, () => isThere = true);

                    while (!isThere)
                    {
                        if (!person.IsAlive || isSpotted)
                            yield break;

                        yield return null;
                    }
                }

                // Towards the middle, where the others are.
                person.Stand(false, new Vector3(0f, 0f, 11f));

                for (float rest = SniperPlace.Number(word[2]); rest > 0f; rest -= Time.deltaTime)
                {
                    if (!person.IsAlive || isSpotted)
                        yield break;

                    yield return null;
                }
            }
        }
        while (again);
    }

    private IEnumerator ArriveCo()
    {
        const float drives = 1.6f, from = -40f;
        Vector3 stop = SniperPlace.At(contract.Walk.Split(' '), 0);
        Transform car = place.Car(from, true);
        JobBuilder.Whiten(car.gameObject, false);

        while (since < contract.ComesAt - drives)
            yield return null;

        for (float t = 0f; t < 1f; t += Time.deltaTime / drives)
        {
            car.localPosition = new Vector3(Mathf.Lerp(from, stop.x, 1f - (1f - t) * (1f - t)), 0f, SniperPlace.RoadAt);
            yield return null;
        }

        if (isSpotted)
        {
            Lose("He heard you and drove on!");
            yield break;
        }

        man.transform.localPosition = stop;
        man.gameObject.SetActive(true);
        yield return null;
        place.Tidy();
        hasCome = true;
        Hud.ShowGoal("There he is!");
        yield return WalkCo(man, contract.Walk, false);

        if (!isSpotted && man.IsAlive)
            Lose("He is inside. Too late!");
    }

    // Seconds until the next moment, or what is left of this one. False when there is none any more.
    private bool Moment(out bool isNow, out float seconds)
    {
        isNow = false;
        seconds = 0f;

        for (int i = 0; i < contract.Windows.Length; i += 2)
        {
            float begins = contract.Windows[i], ends = begins + contract.Windows[i + 1];

            if (since >= ends)
                continue;

            isNow = since >= begins;
            seconds = (isNow ? ends : begins) - since;
            return true;
        }

        return false;
    }

    private bool IsNow
    {
        get
        {
            bool isNow;
            float seconds;
            return contract.ComesAt > 0f ? hasCome : Moment(out isNow, out seconds) && isNow;
        }
    }

    private void Update()
    {
        if (!isStarted || GameManager.GameOver)
            return;

        if (!rifle.IsBusy)
            CheckPeople();

        if (IsOver)
        {
            rifle.Hud.ShowWatch(null, false);
            return;
        }

        since += Time.deltaTime;

        if (contract.ComesAt > 0f)
            ShowTime();
        else
            ShowMoment();
    }

    private void CheckPeople()
    {
        foreach (SniperActor one in doubles)
        {
            if (!one.IsAlive)
            {
                Lose("That was the wrong man!");
                return;
            }
        }

        if (!man.IsAlive)
            Win();
    }

    private void ShowMoment()
    {
        bool isNow;
        float seconds;
        bool isComing = Moment(out isNow, out seconds);
        bool isBell = contract.Noise == "bell";

        if (isBell)
            place.Ring(isNow);

        if (isNow && Time.time > nextRocket)
        {
            nextRocket = Time.time + (isBell ? 0.75f : 0.32f);

            if (isBell)
                SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
            else
                place.Firework();
        }

        if (isSpotted)
            rifle.Hud.ShowWatch("HE RUNS!", false);
        else if (isComing)
            rifle.Hud.ShowWatch(isNow ? "SHOOT NOW!  " + seconds.ToString("0.0") : (isBell ? "THE BELL RINGS IN " : "FIREWORKS IN ") + Mathf.CeilToInt(seconds), isNow);
        else
        {
            rifle.Hud.ShowWatch("HE IS LEAVING!", true);

            if (!isLeaving)
                Leave(hurries, "He got away!");

            isLeaving = true;
        }
    }

    private void ShowTime()
    {
        float left = contract.ComesAt - since;

        if (left > 0f)
            rifle.Hud.ShowWatch("7:59:" + Mathf.FloorToInt(60f - left).ToString("00"), false);
        else
            rifle.Hud.ShowWatch(isSpotted ? "HE RUNS!" : "8:00  SHOOT!", !isSpotted);
    }

    private void Leave(float speed, string tooLate)
    {
        if (walk != null)
            StopCoroutine(walk);

        man.Go(door, speed, () => Lose(tooLate));
    }

    public override bool IsLast(RaycastHit hit)
    {
        return Owns(man.Human, hit);
    }

    // Nobody hears a thing at the right moment. Otherwise everybody runs or hides.
    public override void OnShot(bool wasGood)
    {
        if (isSpotted || IsOver || contract.ComesAt <= 0f && (IsNow || isLeaving))
            return;

        wasInTime &= hasCome;
        isSpotted = true;

        foreach (SniperActor guest in guests)
        {
            if (guest.IsAlive)
                guest.Cower();
        }

        if (!man.IsAlive || contract.ComesAt > 0f && !hasCome)
            return;

        Hud.ShowGoal(contract.ComesAt > 0f ? "Missed! He runs!" : "Too early! They heard you!");
        Leave(flees, "He got away!");
    }

    // One star is for the right moment.
    protected override int Stars { get { return wasInTime ? JobStats.Count() : 1; } }

    public override bool MayShoot { get { return IsNow || isSpotted || isLeaving; } }

    public override bool FindTarget(out Vector3 target)
    {
        bool isThere = man.IsAlive && man.gameObject.activeInHierarchy;
        target = isThere ? HeadOf(man) : Vector3.zero;
        return isThere;
    }
}
