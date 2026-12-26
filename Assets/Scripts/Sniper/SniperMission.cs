using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>What both kinds of sniper jobs have in common: how they begin and how they end.</summary>
public abstract class SniperMission : MonoBehaviour
{
    protected SniperCatalog.Contract contract;
    protected SniperPlace place;
    protected SniperRifle rifle;

    private const float farthest = 150f; // metres: everything here is farther away than in the other jobs
    private int number;
    private float shadowsBefore;

    /// <summary>Won or lost.</summary>
    public bool IsOver { get; private set; }

    protected static JobHud Hud { get { return GameManager.Instance.Hud; } }
    protected static PlayerScript Jimmy { get { return GameManager.Instance.RequestPlayerScript(); } }

    /// <summary>A few words when he looks through the scope for the first time.</summary>
    protected abstract string Hint { get; }

    /// <summary>Is a hit there any good? Iron, for example, stops a bullet.</summary>
    public virtual bool Counts(RaycastHit hit) { return true; }

    /// <summary>It bounced off.</summary>
    public virtual void OnBounced() { }

    /// <summary>After that one the job is done.</summary>
    public abstract bool IsLast(RaycastHit hit);

    /// <summary>Everybody can hear a shot, and it is over: a good one after its bullet time.</summary>
    public abstract void OnShot(bool wasGood);

    protected abstract void Prepare();
    protected virtual void OnReady() { }
    protected virtual int Stars { get { return JobStats.Count(); } }

    /// <summary>For the test player.</summary>
    public abstract bool FindTarget(out Vector3 target);
    public virtual bool MayShoot { get { return true; } }

    public static void Begin(int number)
    {
        SniperCatalog.Contract contract = SniperCatalog.All[number];
        GameObject obj = new GameObject("SniperMission");
        SniperMission mission = contract.IsRescue ? obj.AddComponent<RescueMission>() : (SniperMission)obj.AddComponent<HitMission>();
        mission.number = number;
        mission.contract = contract;
        mission.place = SniperPlace.Build(contract);
        mission.Prepare();
        JobBuilder.Whiten(mission.place.Yard.gameObject, false);
        mission.rifle = SniperRifle.Create(mission, mission.place.Yard.TransformPoint(0f, SniperPlace.EyeHeight, SniperPlace.EyeAt), contract.Wind);
        mission.StartCoroutine(mission.IntroCo());
    }

    private void SeeFar()
    {
        Camera view = CameraManager.Instance.MainCamera;
        view.farClipPlane = farthest;
        RenderSettings.fogStartDistance = 55f;
        RenderSettings.fogEndDistance = farthest;
        Canvas sky = GameObject.Find("GameBg").GetComponentInParent<Canvas>().rootCanvas;
        sky.planeDistance = farthest - 1f;

        // It is kept in a file of the project, so it has to go back afterwards.
        shadowsBefore = UniversalRenderPipeline.asset.shadowDistance;
        UniversalRenderPipeline.asset.shadowDistance = 95f;
    }

    private void OnDestroy()
    {
        if (shadowsBefore > 0f)
            UniversalRenderPipeline.asset.shadowDistance = shadowsBefore;
    }

    // Jimmy on his roof, and then through his scope.
    private IEnumerator IntroCo()
    {
        const float looks = 1.9f, goes = 0.8f, view = 50f; // seconds, degrees
        SeeFar();
        Transform jimmy = Jimmy.transform;
        jimmy.position = place.JimmyStands;
        jimmy.rotation = Quaternion.identity;
        jimmy.GetComponent<HumanItemsManagementHolder>().HoldSniper();
        Transform eye = rifle.View.transform;
        Hud.ShowStash(0, 0);
        Hud.ShowGoal(contract.Name);

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / looks)
        {
            eye.position = jimmy.TransformPoint(Mathf.Lerp(3.6f, 2.5f, t), 2.6f, Mathf.Lerp(4.6f, 5.2f, t));
            eye.rotation = Quaternion.LookRotation(jimmy.position + Vector3.up * 1.7f - eye.position);
            rifle.View.fieldOfView = view;
            yield return null;
            place.Tidy();
        }

        Vector3 from = jimmy.TransformPoint(1.1f, 3.4f, -2.6f);
        Quaternion turn = Quaternion.Euler(12f, 0f, 0f);

        for (float t = 0f; t < 1f; t += Time.unscaledDeltaTime / goes)
        {
            rifle.LookThrough(Mathf.SmoothStep(0f, 1f, t), from, turn, view);
            yield return null;
        }

        rifle.IsReady = true;
        Hud.ShowGoal(Hint);
        OnReady();
    }

    protected void Lose(string why)
    {
        if (IsOver)
            return;

        IsOver = true;
        GameManager.Instance.FailJob(why);
    }

    protected void Win()
    {
        if (IsOver || GameManager.GameOver)
            return;

        IsOver = true;
        StartCoroutine(WinCo());
    }

    /// <summary>The last look at the yard.</summary>
    protected virtual IEnumerator FarewellCo()
    {
        yield return new WaitForSecondsRealtime(0.6f);
    }

    private IEnumerator WinCo()
    {
        const float view = 50f;
        yield return FarewellCo();
        Transform jimmy = Jimmy.transform, eye = rifle.View.transform;
        GameManager.Instance.ThrowConfetti();
        GameManager.Instance.OnSniperWon(number, Stars);

        for (float t = 0f; ; t += Time.unscaledDeltaTime)
        {
            float turn = Mathf.Sin(t * 0.25f) * 0.5f;
            eye.position = jimmy.TransformPoint(Mathf.Sin(turn) * 5.4f, 2.4f, Mathf.Cos(turn) * 5.4f);
            eye.rotation = Quaternion.LookRotation(jimmy.position + Vector3.up * 1.6f - eye.position);
            rifle.View.fieldOfView = view;
            yield return null;
        }
    }

    protected static bool Owns(HumanScript human, RaycastHit hit)
    {
        HumanBodyPartScript part = hit.collider.GetComponent<HumanBodyPartScript>();
        return part != null && human != null && part.HumanParentScript == human;
    }

    protected static Vector3 HeadOf(SniperActor person)
    {
        foreach (HumanBodyPartScript part in person.GetComponentsInChildren<HumanBodyPartScript>())
        {
            if (part.isEnemyHead)
                return part.GetComponent<Collider>().bounds.center;
        }

        return person.transform.position + Vector3.up * 2.3f;
    }
}
