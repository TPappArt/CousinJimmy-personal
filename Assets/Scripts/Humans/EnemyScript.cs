using System.Collections;
using UnityEngine;

public class EnemyScript : HumanScript
{
    [Header("Enemy Specific Props")]
    public bool IsHostile = false;
    [SerializeField] private GameObject enemySkin;
    [SerializeField] private GameObject angerParticle;

    private const float hiddenDepth = 2.4f, riseTime = 0.35f, nextShot = 2.4f;

    /// <summary>Real seconds between seeing Jimmy and shooting him.</summary>
    [HideInInspector] public float Patience = 5f;

    public bool IsBoss { get; private set; }
    public bool IsMarked { get; private set; }

    private int health = 1, fullHealth = 1;
    private string bossName;
    private GameObject mark;
    private bool isHidden;
    private Vector3 standingAt;

    private Transform playerBodyPartToShoot;
    private bool lookAtPlayer;
    private Vector3 lookPos;
    private Quaternion lookRotation;
    private Coroutine startShootingCo;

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
        Patience += 1f;
        mark = ModelLibrary.Prop("target_mark", transform);
        mark.transform.localPosition = Vector3.up * 2.95f;
        mark.transform.localScale = Vector3.one * 1.3f;
        return this;
    }

    public EnemyScript MakeBoss(int strength, string title)
    {
        IsBoss = true;
        health = fullHealth = strength;
        bossName = title;
        Patience += 1.5f + strength * 0.35f;
        transform.localScale *= 1.4f;
        return this;
    }

    public override bool TakeHit(int damage)
    {
        health -= damage;

        if (IsBoss)
            GameManager.Instance.Hud.ShowBoss(bossName, health, fullHealth);

        return health <= 0;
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
        playerBodyPartToShoot = GameManager.Instance.RequestPlayerScript().ReturnHumanBodyPart(8).transform;
    }

    private void Update()
    {
        if(IsHostile && !lookAtPlayer)
        {
            enemySkin.layer = LayerMask.NameToLayer("Enemy");
            UpdateHumanState(1);
            startShootingCo = StartCoroutine(OnStartShootingCo());

            if (isHidden)
                StartCoroutine(RiseCo());

            if (IsBoss)
                GameManager.Instance.Hud.ShowBoss(bossName, health, fullHealth);

            lookAtPlayer = true;
        }

        if (lookAtPlayer)
        {
            lookPos = playerBodyPartToShoot.position - transform.position;
            lookPos.y = 0;
            lookRotation = Quaternion.LookRotation(lookPos);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 12f);
        }
    }

    private IEnumerator OnStartShootingCo()
    {
        angerParticle.SetActive(true);

        yield return new WaitForSecondsRealtime(Patience + GameManager.Instance.ExtraPatience);

        if (IsMarked)
        {
            GameManager.Instance.FailJob("The marked man got away!");
            yield break;
        }

        // One burst is deadly, unless it hits a crate or an iron flask.
        while (!GameManager.GameOver)
        {
            OnShoot(playerBodyPartToShoot);
            yield return new WaitForSecondsRealtime(nextShot);
        }
    }

    private void OnDestroy()
    {
        if(startShootingCo != null)
            StopCoroutine(startShootingCo);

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
