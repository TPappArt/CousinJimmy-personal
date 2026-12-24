using System.Collections;
using UnityEngine;

public class EnemyScript : HumanScript
{
    [Header("Enemy Specific Props")]
    public bool IsHostile = false;
    [SerializeField] private GameObject enemySkin;
    [SerializeField] private GameObject angerParticle;

    private Transform playerBodyPartToShoot;
    private bool lookAtPlayer;
    private Vector3 lookPos;
    private Quaternion lookRotation;
    private Coroutine startShootingCo;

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

        yield return new WaitForSecondsRealtime(5f);

        OnShoot(playerBodyPartToShoot);

        yield return null;
    }

    private void OnDestroy()
    {
        if(startShootingCo != null)
            StopCoroutine(startShootingCo);

        angerParticle.SetActive(false);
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
