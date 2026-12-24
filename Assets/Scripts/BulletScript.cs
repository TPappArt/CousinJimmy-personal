using System.Collections;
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
            if(Physics.SphereCast(sphereRay, 0.2f, out hit, 1f, -1, QueryTriggerInteraction.Ignore))
            {
                hitTag = hit.transform.tag;

                switch(hitTag)
                {
                    case "BreakableItem" :
                        hit.transform.GetComponent<BreakableItemScript>().OnBreak();
                        break;
                    case "Human":
                        if (hitBodyPartId != hit.transform.gameObject.GetInstanceID())
                        {
                            hit.transform.GetComponent<HumanBodyPartScript>().OnHumanDeath((hit.point - startPos).normalized);
                            Instantiate(bloodObjPrefab, hit.point, Quaternion.identity);
                            hitBodyPartId = hit.transform.gameObject.GetInstanceID();
                            //Debug.LogError("BulletHit : " + hit.transform.name + "| ID : " + hit.transform.gameObject.GetInstanceID());
                        }
                        break;
                    case "Untagged":
                        Destroy(gameObject);
                        break;
                }
            }
        }
    }

    public void OnMoveBullet(Vector3 targetPos)
    {
        startPos = transform.position;

        transform.LookAt(targetPos);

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
