using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    [HideInInspector] public bool IsEnemyBullet;
    [SerializeField] private float speed = 5f;
    [SerializeField] private GameObject bloodObjPrefab;
    [SerializeField] private GameObject muzzleFlashPrefab;

    private bool isMove = false;
    private RaycastHit hit;
    private Vector3 startPos;
    private int hitBodyPartId = 0;
    private string hitTag;

    //for enemyBullet
    private float moveTransition;
    private Vector3 targetPosition;
    private float speedByDistance;
    private HumanBodyPartScript bodyPartScript;

    //for Jimmy's bullets
    private int damage = 1;
    private bool pierces;
    private float blast;
    private bool hasHit;
    private readonly HashSet<HumanScript> humansHit = new HashSet<HumanScript>();

    /// <summary>Gives the bullet the powers of the gun that fires it.</summary>
    public void Load(Arsenal.Gun gun)
    {
        damage = gun.Damage;
        pierces = gun.Pierces;
        blast = gun.Blast;
    }

    private void CountHit()
    {
        if (hasHit || IsEnemyBullet)
            return;

        hasHit = true;
        ++JobStats.Hits;
    }

    private void Explode(Vector3 point)
    {
        ShootTarget.Explode(point, blast, damage);
        isMove = false;
        Destroy(gameObject);
    }

    // Returns false when the bullet ends here.
    private bool HitHuman(HumanBodyPartScript part)
    {
        HumanScript human = part.HumanParentScript;

        // Enemies do not shoot each other or the people in between.
        if (IsEnemyBullet && !(human is PlayerScript))
            return true;

        if (!IsEnemyBullet && human is PlayerScript)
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
        part.OnHumanDeath((hit.point - startPos).normalized, damage);
        return pierces;
    }


    private void FixedUpdate()
    {
        if(isMove)
        {
            if(!IsEnemyBullet)
            {
                transform.Translate(transform.forward * speed * Time.fixedUnscaledDeltaTime, Space.World);
            }
            else
            {
                moveTransition += speedByDistance * Time.fixedUnscaledDeltaTime;
                transform.position = Vector3.Lerp(startPos, targetPosition, moveTransition);

                if(moveTransition >= 1f)
                {
                    bodyPartScript.OnHumanDeath((targetPosition - startPos).normalized);
                    Destroy(gameObject);
                    isMove = false;
                }
            }

            Ray sphereRay = new Ray(transform.position, transform.forward);
            if(isMove && Physics.SphereCast(sphereRay, 0.2f, out hit, 1f, -1, QueryTriggerInteraction.Ignore))
            {
                hitTag = hit.transform.tag;
                ShootTarget target = hit.collider.GetComponent<ShootTarget>();

                if (target != null && !IsEnemyBullet)
                {
                    CountHit();
                    target.Break();

                    if (!pierces)
                    {
                        isMove = false;
                        Destroy(gameObject);
                    }

                    return;
                }

                if (blast > 0f && (hitTag == "Untagged" || hitTag == "Human" && !(hit.transform.GetComponent<HumanBodyPartScript>().HumanParentScript is PlayerScript)))
                {
                    CountHit();
                    Explode(hit.point);
                    return;
                }

                switch(hitTag)
                {
                    case "BreakableItem" :
                        if (!IsEnemyBullet)
                            CountHit();

                        hit.transform.GetComponent<BreakableItemScript>().OnBreak();
                        break;
                    case "Human":
                        if (!HitHuman(hit.transform.GetComponent<HumanBodyPartScript>()))
                        {
                            isMove = false;
                            Destroy(gameObject);
                        }
                        break;
                    case "Untagged":
                        Destroy(gameObject);
                        break;
                }
            }
        }
    }

    public void OnMoveBullet(Vector3 targetPos, bool withFlash = true)
    {
        startPos = transform.position;

        transform.LookAt(targetPos);

        if (withFlash)
            Instantiate(muzzleFlashPrefab, transform.position, transform.rotation);

        StartCoroutine(OnDestroyCo());

        isMove = true;
    }

    public void OnMoveBullet(Transform shootedTransform)
    {
        startPos = transform.position;

        transform.LookAt(shootedTransform.position);

        Instantiate(muzzleFlashPrefab, transform.position, transform.rotation);

        StartCoroutine(OnDestroyCo());

        targetPosition = shootedTransform.position + new Vector3(0f, 0.3f, 0f);
        speedByDistance = speed / (Vector3.Distance(startPos, targetPosition) / speed) / 63f;

        bodyPartScript = shootedTransform.GetComponent<HumanBodyPartScript>();

        IsEnemyBullet = true;
        isMove = true;
    }

    private IEnumerator OnDestroyCo()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        //yield return new WaitForSeconds(0.5f);

        Destroy(gameObject);

        yield return null;
    }
}
