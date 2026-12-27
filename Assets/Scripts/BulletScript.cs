using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [HideInInspector] public bool IsEnemyBullet;
    [SerializeField] private float speed = 5f;
    [SerializeField] private GameObject bloodObjPrefab;
    [SerializeField] private GameObject muzzleFlashPrefab;

    public GameObject Blood { get { return bloodObjPrefab; } }

    private bool isMove = false;
    private RaycastHit hit;
    private Vector3 startPos;
    private int hitBodyPartId = 0;
    private string hitTag;

    //for enemyBullet
    private const float slowFlight = 1.3f, fastFlight = 0.7f; // seconds: slow as long as it can be dodged
    private const float enemyBulletSize = 1.9f;
    private float flightTime;
    private float moveTransition;
    private bool hasPassed;
    private Vector3 targetPosition;
    private HumanBodyPartScript bodyPartScript;

    //for Jimmy's bullets
    private int damage = 1;
    private bool pierces;
    private bool sparesFriends; // aimed at an enemy: it flies past a bystander in between
    private bool isForHead;
    private Pull pull;
    private float blast;
    private readonly HashSet<HumanScript> humansHit = new HashSet<HumanScript>();

    /// <summary>Everything that flies out at one pull of the trigger counts as one shot.</summary>
    public class Pull
    {
        public HumanScript HeadOf;  // Jimmy aimed right at this one's head
        public bool IsForFriend, HasHit;
    }

    /// <summary>Gives the bullet the powers of the gun that fires it. Only the first one can be a headshot.</summary>
    public void Load(Arsenal.Gun gun, Pull from, bool isFirst, bool isStraight)
    {
        pull = from;
        isForHead = isFirst && from.HeadOf != null;
        sparesFriends = !from.IsForFriend && isStraight;
        damage = gun.Damage;
        pierces = gun.Pierces;
        blast = gun.Blast;
    }

    private void CountHit()
    {
        if (IsEnemyBullet || pull == null || pull.HasHit)
            return;

        pull.HasHit = true;
        ++JobStats.Hits;
    }

    // Returns false when the bullet ends here.
    private bool HitHuman(HumanBodyPartScript part)
    {
        HumanScript human = part.HumanParentScript;

        // Enemies do not shoot each other or the people in between.
        if (IsEnemyBullet && !(human is PlayerScript))
            return true;

        if (human is PlayerScript && (!IsEnemyBullet || ((PlayerScript)human).IsSafe))
            return true;

        if (sparesFriends && human is FriendlyScript)
            return true;

        // Somebody who is down already: push him and fly on.
        if (human == null || human.IsDead)
        {
            if (hitBodyPartId != part.gameObject.GetInstanceID())
            {
                hitBodyPartId = part.gameObject.GetInstanceID();
                part.OnHumanDeath((hit.point - startPos).normalized);
            }

            return true;
        }

        if (!humansHit.Add(human))
            return true;

        CountHit();
        Instantiate(bloodObjPrefab, hit.point, Quaternion.identity);
        part.OnHumanDeath((hit.point - startPos).normalized, damage, isForHead && human == pull.HeadOf);
        return pierces;
    }


    private void FixedUpdate()
    {
        if (!isMove)
            return;

        Vector3 from = transform.position;

        if (!IsEnemyBullet)
        {
            transform.Translate(transform.forward * speed * Time.fixedUnscaledDeltaTime, Space.World);
        }
        else
        {
            moveTransition += Time.fixedUnscaledDeltaTime / flightTime;
            transform.position = Vector3.LerpUnclamped(startPos, targetPosition, moveTransition);

            // He stepped aside, so it flies past him.
            if (hasPassed || moveTransition >= 1f && GameManager.Instance.RequestPlayerScript().IsSafe)
            {
                hasPassed = true;
                return;
            }

            if (moveTransition >= 1f)
            {
                bodyPartScript.OnHumanDeath((targetPosition - startPos).normalized);
                End();
                return;
            }
        }

        // On a slow device one step can be longer than a man is wide, so look at all of it.
        const float ahead = 1f;
        RaycastHit[] hits = Physics.SphereCastAll(from, 0.2f, transform.forward, Vector3.Distance(from, transform.position) + ahead, -1, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit next in hits)
        {
            hit = next;

            // It began inside of this one, and then there is no point.
            if (hit.distance <= 0f)
                hit.point = from;

            if (!FliesOn())
            {
                End();
                return;
            }
        }
    }

    private void End()
    {
        isMove = false;
        Destroy(gameObject);
    }

    // What the bullet does to the thing in "hit". False when it ends there.
    private bool FliesOn()
    {
        hitTag = hit.transform.tag;
        ShootTarget target = hit.collider.GetComponent<ShootTarget>();

        if (target != null && IsEnemyBullet && target.IsOnlyForJimmy)
            return true;

        if (target != null && !IsEnemyBullet)
        {
            CountHit();
            target.Hit(damage);
            return pierces;
        }

        HumanBodyPartScript part = hitTag == "Human" ? hit.transform.GetComponent<HumanBodyPartScript>() : null;

        if (blast > 0f && (hitTag == "Untagged" && hit.distance > 0f || part != null && !(part.HumanParentScript is PlayerScript)))
        {
            CountHit();
            ShootTarget.Explode(hit.point, blast, damage);
            return false;
        }

        switch (hitTag)
        {
            case "BreakableItem":
                if (!IsEnemyBullet)
                    CountHit();

                hit.transform.GetComponent<BreakableItemScript>().OnBreak(!IsEnemyBullet);
                return true;
            case "Human":
                return HitHuman(part);
            case "Untagged":
                return hit.distance <= 0f;
            default:
                return true;
        }
    }

    public void OnMoveBullet(Vector3 targetPos, bool withFlash = true)
    {
        startPos = transform.position;

        transform.LookAt(targetPos);

        if (withFlash)
            Instantiate(muzzleFlashPrefab, transform.position, transform.rotation);

        StartCoroutine(OnDestroyCo(0.5f));

        isMove = true;
    }

    public void OnMoveBullet(Transform shootedTransform)
    {
        startPos = transform.position;

        transform.LookAt(shootedTransform.position);

        Instantiate(muzzleFlashPrefab, transform.position, transform.rotation);

        flightTime = GameManager.Instance.RequestPlayerScript().CanDodge ? slowFlight : fastFlight;
        StartCoroutine(OnDestroyCo(flightTime * 1.6f));
        transform.localScale *= enemyBulletSize;
        GameManager.Instance.RequestPlayerScript().Threaten(flightTime);

        targetPosition = shootedTransform.position + new Vector3(0f, 0.3f, 0f);

        bodyPartScript = shootedTransform.GetComponent<HumanBodyPartScript>();

        IsEnemyBullet = true;
        isMove = true;
    }

    private IEnumerator OnDestroyCo(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);

        Destroy(gameObject);

        yield return null;
    }
}
